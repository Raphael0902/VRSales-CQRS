import os
import sys
import argparse
import json
import xml.etree.ElementTree as ET
import glob

def parse_csproj_dependencies(csproj_path):
    """
    Parses a .csproj file and returns a list of referenced project paths.
    """
    dependencies = []
    try:
        tree = ET.parse(csproj_path)
        root = tree.getroot()

        # Look for ProjectReference
        for item in root.findall(".//ProjectReference"):
            inc = item.get("Include")
            if inc:
                # Resolve relative path to absolute or normalized path
                base_dir = os.path.dirname(csproj_path)
                abs_path = os.path.normpath(os.path.join(base_dir, inc.replace('\\', '/')))
                dependencies.append(abs_path)
    except Exception as e:
        print(f"Error parsing {csproj_path}: {e}", file=sys.stderr)
    return dependencies

def build_dependency_graph(root_dir):
    """
    Scans for all .csproj files and builds a dependency graph.
    Returns:
        forward_graph: {project_path: [dependencies]}
        reverse_graph: {project_path: [dependents]}
        project_map: {normalized_path: project_path}
    """
    forward_graph = {}
    reverse_graph = {}
    project_map = {}

    # Find all csproj files in root_dir (recursive)
    csproj_files = glob.glob(os.path.join(root_dir, '**/*.csproj'), recursive=True)

    for proj in csproj_files:
        norm_proj = os.path.normpath(proj)
        project_map[norm_proj] = norm_proj
        if norm_proj not in forward_graph:
            forward_graph[norm_proj] = []
        if norm_proj not in reverse_graph:
            reverse_graph[norm_proj] = []

    for proj in csproj_files:
        norm_proj = os.path.normpath(proj)
        deps = parse_csproj_dependencies(proj)
        forward_graph[norm_proj] = deps

        for dep in deps:
            # Check if dependency is tracked in our map
            if dep in project_map:
                if dep not in reverse_graph:
                    reverse_graph[dep] = []
                reverse_graph[dep].append(norm_proj)
            else:
                # Could be external or not found
                pass

    return forward_graph, reverse_graph, project_map

def get_affected_projects(changed_files, project_map, reverse_graph, root_dir):
    """
    Determines which projects are affected by the changed files.
    """
    affected_roots = set()

    sorted_projects = sorted(project_map.keys(), key=lambda x: len(x), reverse=True)

    for file in changed_files:
        file_abs = os.path.normpath(os.path.abspath(file))

        matched_proj = None
        for proj in sorted_projects:
            proj_dir = os.path.dirname(proj)
            # If file is inside the project folder
            if file_abs.startswith(os.path.abspath(proj_dir)):
                matched_proj = proj
                break

        if matched_proj:
            affected_roots.add(matched_proj)

    # Propagate impacts
    affected_total = set(affected_roots)
    queue = list(affected_roots)

    while queue:
        current = queue.pop(0)
        dependents = reverse_graph.get(current, [])
        for dep in dependents:
            if dep not in affected_total:
                affected_total.add(dep)
                queue.append(dep)

    return list(affected_total)

def main():
    parser = argparse.ArgumentParser(description='Analyze impact of changes.')
    parser.add_argument('--files', type=str, help='Comma separated list of changed files', required=True)
    parser.add_argument('--root', type=str, default='.', help='Root directory of the repo')

    args = parser.parse_args()

    changed_files = [f.strip() for f in args.files.split(',') if f.strip()]
    root_dir = os.path.abspath(args.root)

    # Build Graph from ROOT to include 'tests/' and 'src/'
    f_graph, r_graph, p_map = build_dependency_graph(root_dir)

    # Analyze DotNet Impact
    affected_dotnet = get_affected_projects(changed_files, p_map, r_graph, root_dir)

    # Filter out Experimental Projects (WASM, Native)
    filtered_dotnet = []
    for proj in affected_dotnet:
        # Check if project is in src/wasm or src/native
        rel = os.path.relpath(proj, root_dir)
        if rel.startswith("src/wasm") or rel.startswith("src/native"):
            continue
        filtered_dotnet.append(proj)

    affected_dotnet = filtered_dotnet

    run_cli = False
    run_web = False

    core_keywords = ['Domain', 'SharedKernel', 'Core']
    core_affected = False

    for proj in affected_dotnet:
        if any(k in proj for k in core_keywords):
            core_affected = True
            break

    for f in changed_files:
        if f.startswith('Client/cli'):
            run_cli = True
        if f.startswith('.web-book'):
            run_web = True

    total_projects = len(p_map)
    affected_count = len(affected_dotnet)

    strategy = "BUILD_MATRIX"

    if total_projects > 0:
        impact_ratio = affected_count / total_projects
        if impact_ratio > 0.3 or core_affected:
            strategy = "BUILD_ALL_SLN"

    matrix_dotnet = []
    if strategy == "BUILD_MATRIX":
        for p in affected_dotnet:
            rel_path = os.path.relpath(p, root_dir)
            matrix_dotnet.append(rel_path)

    output = {
        "strategy": strategy,
        "matrix_dotnet": matrix_dotnet,
        "run_cli": run_cli,
        "run_web": run_web
    }

    print(json.dumps(output))

if __name__ == "__main__":
    main()
