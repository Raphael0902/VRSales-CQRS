package main

import (
	"context"
	"fmt"
	"os"
	"os/exec"
	"path/filepath"
	"runtime"

	wailsruntime "github.com/wailsapp/wails/v2/pkg/runtime"
	"gopkg.in/yaml.v3"
)

// Application struct
type Application struct {
	ctx context.Context
}

// DockerCompose represents the top-level structure of a docker-compose.yml file
type DockerCompose struct {
	Version  string             `yaml:"version"`
	Services map[string]Service `yaml:"services"`
	Networks map[string]Network `yaml:"networks,omitempty"`
	Volumes  map[string]Volume  `yaml:"volumes,omitempty"`
}

// Service represents a single service in docker-compose
type Service struct {
	Image         string      `yaml:"image,omitempty"`
	Build         any         `yaml:"build,omitempty"`
	ContainerName string      `yaml:"container_name,omitempty"`
	Restart       string      `yaml:"restart,omitempty"`
	Environment   []string    `yaml:"environment,omitempty"`
	Volumes       []string    `yaml:"volumes,omitempty"`
	Ports         []string    `yaml:"ports,omitempty"`
	Networks      []string    `yaml:"networks,omitempty"`
	DependsOn     []string    `yaml:"depends_on,omitempty"`
	CapAdd        []string    `yaml:"cap_add,omitempty"`
	Command       any         `yaml:"command,omitempty"`
}

// Network represents a network definition
type Network struct {
	Driver string `yaml:"driver,omitempty"`
}

// Volume represents a volume definition (can be empty)
type Volume struct{}

// NewApplication creates a new Application application struct
func NewApplication() *Application {
	return &Application{}
}

// startup is called when the app starts. The context is saved
// so we can call the runtime methods
func (a *Application) startup(ctx context.Context) {
	a.ctx = ctx

	// Implement proportional sizing logic
	// Target Ratios based on 1280x1024 window on a 1920x1080 screen
	// Width Ratio: 1280 / 1920 = 0.6666...
	// Height Ratio: 1024 / 1080 = 0.9481...
	const widthRatio = 1280.0 / 1920.0
	const heightRatio = 1024.0 / 1080.0

	screens, err := wailsruntime.ScreenGetAll(ctx)
	if err == nil && len(screens) > 0 {
		// Use the first screen (usually primary) for calculation
		// Ideally we would find which screen the window is on, but at startup it's usually primary
		primaryScreen := screens[0]
		for _, s := range screens {
			if s.IsPrimary {
				primaryScreen = s
				break
			}
		}

		screenWidth := float64(primaryScreen.Size.Width)
		screenHeight := float64(primaryScreen.Size.Height)

		newWidth := int(screenWidth * widthRatio)
		newHeight := int(screenHeight * heightRatio)

		// Set the size
		wailsruntime.WindowSetSize(ctx, newWidth, newHeight)

		// Center the window
		wailsruntime.WindowCenter(ctx)
	}
}

// getServiceDefinitions returns a map of all available services.
func getServiceDefinitions() map[string]Service {
	return map[string]Service{
		"storia-api": {
			Build: map[string]string{
				"context":    "../..", // Relative to Client/setup dir
				"dockerfile": "../../Dockerfile",
			},
			ContainerName: "storia-api",
			Restart:       "unless-stopped",
			Environment: []string{
				"ASPNETCORE_URLS=http://+:8080",
				"ASPNETCORE_ENVIRONMENT=Development",
				"ConnectionStrings__DefaultConnection=Host=postgres-db;Port=5432;Database=storia_db;Username=storia_user;Password=YourSecurePassword123",
				"DatabaseProvider__Provider=PostgreSql",
			},
			Networks:  []string{"storia-net"},
			DependsOn: []string{"postgres-db"},
		},
		"postgres-db": {
			Image:         "postgres:15-alpine",
			ContainerName: "postgres-db",
			Restart:       "unless-stopped",
			Environment: []string{
				"POSTGRES_DB=storia_db",
				"POSTGRES_USER=storia_user",
				"POSTGRES_PASSWORD=YourSecurePassword123",
			},
			Volumes:  []string{"postgres_data:/var/lib/postgresql/data"},
			Networks: []string{"storia-net"},
			Ports:    []string{"5432:5432"},
		},
		"redis": {
			Image:         "redis:7-alpine",
			ContainerName: "redis-cache",
			Restart:       "unless-stopped",
			Networks:      []string{"storia-net"},
			Ports:         []string{"6379:6379"},
		},
		"rabbitmq": {
			Image:         "rabbitmq:3-management-alpine",
			ContainerName: "rabbitmq",
			Restart:       "unless-stopped",
			Environment: []string{
				"RABBITMQ_DEFAULT_USER=guest",
				"RABBITMQ_DEFAULT_PASS=guest",
			},
			Networks: []string{"storia-net"},
			Ports:    []string{"5672:5672", "15672:15672"},
		},
		"elasticsearch": {
			Image:         "elasticsearch:8.11.1",
			ContainerName: "elasticsearch",
			Restart:       "unless-stopped",
			Environment: []string{
				"discovery.type=single-node",
				"xpack.security.enabled=false",
				"ES_JAVA_OPTS=-Xms512m -Xmx512m",
			},
			Volumes:  []string{"elasticsearch_data:/usr/share/elasticsearch/data"},
			Networks: []string{"storia-net"},
			Ports:    []string{"9200:9200", "9300:9300"},
		},
		"zeebe": {
			Image:         "camunda/zeebe:8.4.0",
			ContainerName: "zeebe-gateway",
			Restart:       "unless-stopped",
			Environment: []string{
				"ZEEBE_BROKER_EXPORTERS_ELASTICSEARCH_CLASSNAME=io.camunda.zeebe.exporter.ElasticsearchExporter",
				"ZEEBE_BROKER_EXPORTERS_ELASTICSEARCH_ARGS_URL=http://elasticsearch:9200",
				"ZEEBE_BROKER_EXPORTERS_ELASTICSEARCH_ARGS_BULK_SIZE=1",
				"JAVA_OPTS=-Xms512m -Xmx512m",
			},
			Ports:     []string{"8081:8080", "26500:26500"},
			Networks:  []string{"storia-net"},
			DependsOn: []string{"elasticsearch"},
		},
		"vault": {
			Image:         "hashicorp/vault:latest",
			ContainerName: "vault-server",
			Restart:       "unless-stopped",
			Ports:         []string{"8200:8200"},
			Environment: []string{
				"VAULT_ADDR=http://0.0.0.0:8200",
				"VAULT_DEV_ROOT_TOKEN_ID=root",
			},
			CapAdd:   []string{"IPC_LOCK"},
			Networks: []string{"storia-net"},
			Volumes:  []string{"vault_data:/vault/file"},
		},
		"zookeeper": {
			Image:         "confluentinc/cp-zookeeper:latest",
			ContainerName: "zookeeper",
			Restart:       "unless-stopped",
			Environment: []string{
				"ZOOKEEPER_CLIENT_PORT=2181",
				"ZOOKEEPER_TICK_TIME=2000",
			},
			Networks: []string{"storia-net"},
			Ports:    []string{"2181:2181"},
		},
		"kafka": {
			Image:         "confluentinc/cp-kafka:latest",
			ContainerName: "kafka",
			Restart:       "unless-stopped",
			DependsOn:     []string{"zookeeper"},
			Ports:         []string{"9092:9092"},
			Networks:      []string{"storia-net"},
			Environment: []string{
				"KAFKA_BROKER_ID=1",
				"KAFKA_ZOOKEEPER_CONNECT=zookeeper:2181",
				"KAFKA_ADVERTISED_LISTENERS=PLAINTEXT://kafka:9092",
				"KAFKA_OFFSETS_TOPIC_REPLICATION_FACTOR=1",
			},
		},
		"clickhouse": {
			Image:         "clickhouse/clickhouse-server:latest",
			ContainerName: "clickhouse-server",
			Restart:       "unless-stopped",
			Ports:         []string{"8123:8123", "9000:9000"},
			Networks:      []string{"storia-net"},
			Volumes:       []string{"clickhouse_data:/var/lib/clickhouse"},
		},
	}
}

// InstallBinaries builds and installs the native executable from source
func (a *Application) InstallBinaries() string {
	// 1. Define paths
	projectPath := "src/API/Storia.API.csproj"

	// Define install directory
	var installDir string
	if runtime.GOOS == "windows" {
		programFiles := os.Getenv("ProgramFiles")
		if programFiles == "" {
			programFiles = "C:\\Program Files"
		}
		installDir = filepath.Join(programFiles, "Vyst", "Storia")
	} else {
		installDir = "/opt/vyst/storia"
	}

	// 2. Determine RID
	rid := "linux-x64"
	if runtime.GOOS == "windows" {
		rid = "win-x64"
	} else if runtime.GOOS == "darwin" {
		rid = "osx-x64"
	}

	// 3. Compile source code
	// We use "Release" for performance and "--self-contained" to bundle the runtime
	err := a.runCommand("dotnet", "publish", projectPath,
		"-c", "Release",
		"-r", rid,
		"--self-contained", "true",
		"-o", installDir)

	if err != nil {
		return fmt.Sprintf("Error compiling/installing binaries: %v", err)
	}

	return fmt.Sprintf("Successfully installed to: %s", installDir)
}

// GenerateDockerCompose generates a docker-compose.yml file based on selected services
func (a *Application) GenerateDockerCompose(selectedServices []string) error {
	allServices := getServiceDefinitions()

	compose := DockerCompose{
		Version: "3.8",
		Services: map[string]Service{
			"storia-api":  allServices["storia-api"],
			"postgres-db": allServices["postgres-db"],
		},
		Networks: map[string]Network{
			"storia-net": {Driver: "bridge"},
		},
		Volumes: map[string]Volume{
			"postgres_data": {},
		},
	}

	selectedSet := make(map[string]bool)
	for _, s := range selectedServices {
		selectedSet[s] = true
	}

	apiService := compose.Services["storia-api"]

	if selectedSet["redis"] {
		compose.Services["redis-cache"] = allServices["redis"]
		apiService.DependsOn = append(apiService.DependsOn, "redis-cache")
		apiService.Environment = append(apiService.Environment, "ConnectionStrings__Redis=redis-cache:6379", "CacheProvider__Enabled=true", "CacheProvider__Provider=Redis")
	}

	if selectedSet["rabbitmq"] {
		compose.Services["rabbitmq"] = allServices["rabbitmq"]
		apiService.DependsOn = append(apiService.DependsOn, "rabbitmq")
		apiService.Environment = append(apiService.Environment, "RabbitMQ__Host=rabbitmq", "MessageBroker__Enabled=true", "MessageBroker__Provider=RabbitMQ")
	}

	if selectedSet["elasticsearch"] {
		compose.Services["elasticsearch"] = allServices["elasticsearch"]
		compose.Volumes["elasticsearch_data"] = Volume{}
		apiService.DependsOn = append(apiService.DependsOn, "elasticsearch")
		apiService.Environment = append(apiService.Environment, "Elasticsearch__Url=http://elasticsearch:9200", "SearchProvider__Enabled=true", "SearchProvider__Provider=Elasticsearch")
	}

	if selectedSet["zeebe"] {
		if _, ok := compose.Services["elasticsearch"]; !ok {
			compose.Services["elasticsearch"] = allServices["elasticsearch"]
			compose.Volumes["elasticsearch_data"] = Volume{}
			apiService.DependsOn = append(apiService.DependsOn, "elasticsearch")
			apiService.Environment = append(apiService.Environment, "Elasticsearch__Url=http://elasticsearch:9200", "SearchProvider__Enabled=true", "SearchProvider__Provider=Elasticsearch")
		}
		compose.Services["zeebe-gateway"] = allServices["zeebe"]
		apiService.DependsOn = append(apiService.DependsOn, "zeebe-gateway")
		apiService.Environment = append(apiService.Environment, "Zeebe__RestApiUrl=http://zeebe-gateway:8080")
	}

	if selectedSet["vault"] {
		compose.Services["vault-server"] = allServices["vault"]
		compose.Volumes["vault_data"] = Volume{}
		apiService.DependsOn = append(apiService.DependsOn, "vault-server")
		apiService.Environment = append(apiService.Environment, "Vault__Enabled=true", "Vault__Url=http://vault-server:8200", "Vault__Token=root")
	}

	if selectedSet["clickhouse_kafka"] {
		compose.Services["zookeeper"] = allServices["zookeeper"]
		compose.Services["kafka"] = allServices["kafka"]
		compose.Services["clickhouse-server"] = allServices["clickhouse"]
		compose.Volumes["clickhouse_data"] = Volume{}
		apiService.DependsOn = append(apiService.DependsOn, "kafka", "clickhouse-server")
		apiService.Environment = append(apiService.Environment, "MessageBroker__Provider=Kafka", "Kafka__BootstrapServers=kafka:9092")
	}

	compose.Services["storia-api"] = apiService

	yamlData, err := yaml.Marshal(&compose)
	if err != nil {
		return fmt.Errorf("failed to marshal docker-compose config: %w", err)
	}

	projectRoot, err := getProjectRoot()
	if err != nil {
		return fmt.Errorf("failed to find project root: %w", err)
	}

	filePath := filepath.Join(projectRoot, "docker-compose.generated.yml")
	err = os.WriteFile(filePath, yamlData, 0644)
	if err != nil {
		return fmt.Errorf("failed to write docker-compose file: %w", err)
	}

	fmt.Printf("Successfully generated %s\n", filePath)
	return nil
}

// getProjectRoot finds the project root by searching for a marker file.
func getProjectRoot() (string, error) {
	cwd, err := os.Getwd()
	if err != nil {
		return "", err
	}

	for {
		if _, err := os.Stat(filepath.Join(cwd, "go.mod")); err == nil {
			return cwd, nil
		}
		parent := filepath.Dir(cwd)
		if parent == cwd {
			return "", fmt.Errorf("reached filesystem root without finding go.mod")
		}
		cwd = parent
	}
}

// Helper to run commands in the project root
func (a *Application) runCommand(name string, args ...string) error {
	projectRoot, err := getProjectRoot()
	if err != nil {
		return fmt.Errorf("failed to find project root: %w", err)
	}

	cmd := exec.Command(name, args...)
	cmd.Dir = projectRoot
	cmd.Stdout = os.Stdout
	cmd.Stderr = os.Stderr
	return cmd.Run()
}

// PackageDockerTar builds the Docker image and saves it as a .tar file
func (a *Application) PackageDockerTar() error {
	// 1. Build the image
	// Note: We use the Dockerfile at the root
	err := a.runCommand("docker", "build", "-t", "storia-api:latest", "-f", "Dockerfile", ".")
	if err != nil {
		return fmt.Errorf("failed to build docker image: %w", err)
	}

	// 2. Prepare output directory
	ex, _ := os.Executable()
	exPath := filepath.Dir(ex)
	buildDir := filepath.Join(exPath, "..")
	if _, err := os.Stat(buildDir); os.IsNotExist(err) {
		os.MkdirAll(buildDir, 0755)
	}
	outputPath := filepath.Join(buildDir, "storia-api.tar")

	// 3. Save the image
	err = a.runCommand("docker", "save", "-o", outputPath, "storia-api:latest")
	if err != nil {
		return fmt.Errorf("failed to save docker image: %w", err)
	}

	return nil
}

// PackageNativeExecutable builds the self-contained executable using dotnet publish
func (a *Application) PackageNativeExecutable() error {
	// 1. Determine Runtime Identifier (RID)
	rid := "linux-x64" // Default
	if runtime.GOOS == "windows" {
		rid = "win-x64"
	} else if runtime.GOOS == "darwin" {
		rid = "osx-x64"
	}

	// 2. Prepare output directory
	ex, _ := os.Executable()
	exPath := filepath.Dir(ex)
	buildDir := filepath.Join(exPath, "..")
	outputDir := filepath.Join(buildDir, "native-" + rid)

	// 3. Run dotnet publish
	// Project path relative to root
	projectPath := "src/API/Storia.API.csproj"

	err := a.runCommand("dotnet", "publish", projectPath, "-c", "Release", "-r", rid, "--self-contained", "-o", outputDir)
	if err != nil {
		return fmt.Errorf("failed to publish native executable: %w", err)
	}

	return nil
}
