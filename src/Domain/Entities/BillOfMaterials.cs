/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System;
using System.Collections.Generic;
using System.Linq;
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Events.Manufacturing;
using StorIA.Core.Domain.Snapshots;

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Represents a Bill of Materials (BOM) for a product.
    /// </summary>
    /// <remarks>
    /// Aggregate Root defining the recipe/structure of a manufactured good.
    /// Supports versioning.
    /// </remarks>
    public class BillOfMaterials : AggregateRoot
    {
        /// <summary>
        /// Identifier of the tenant.
        /// </summary>
        public Guid TenantId { get; private set; }

        /// <summary>
        /// Name of the BOM.
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Optional description.
        /// </summary>
        public string? Description { get; private set; }

        /// <summary>
        /// Foreign key referencing the item produced by this BOM.
        /// </summary>
        public Guid FinishedGoodId { get; private set; }

        /// <summary>
        /// Quantity produced per batch.
        /// </summary>
        public decimal QuantityProduced { get; private set; }

        /// <summary>
        /// Indicates if this BOM is active for production.
        /// </summary>
        public bool IsActive { get; private set; }

        /// <summary>
        /// Revision version number.
        /// </summary>
        public int BOMVersion { get; private set; }

        /// <summary>
        /// Internal list of components.
        /// </summary>
        private readonly List<BillOfMaterialsLineItem> _components = new List<BillOfMaterialsLineItem>();

        /// <summary>
        /// Collection of raw materials or sub-assemblies required.
        /// </summary>
        public IReadOnlyCollection<BillOfMaterialsLineItem> Components => _components.AsReadOnly();

        /// <summary>
        /// Required for ORM.
        /// </summary>
#pragma warning disable CS8618
        public BillOfMaterials() { }
#pragma warning restore CS8618

        /// <summary>
        /// Creates a new BOM.
        /// </summary>
        public static BillOfMaterials Create(
            Guid tenantId,
            string name,
            string? description,
            Guid finishedGoodId,
            decimal quantityProduced,
            IEnumerable<BillOfMaterialsLineItem> components)
        {
            if (quantityProduced <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantityProduced), "Quantity produced must be positive.");

            var bom = new BillOfMaterials();
            var id = Guid.NewGuid();

            bom.ApplyChange(new BOMCreated_v1(
                id,
                tenantId,
                name,
                description,
                finishedGoodId,
                quantityProduced,
                components.ToList(),
                DateTime.UtcNow
            ));

            return bom;
        }

        /// <summary>
        /// Creates a new revision of the BOM.
        /// </summary>
        public void CreateRevision(IEnumerable<BillOfMaterialsLineItem> newComponents)
        {
            ApplyChange(new BOMRevisionCreated_v1(
                Id,
                BOMVersion + 1,
                newComponents.ToList(),
                DateTime.UtcNow
            ));
        }

        /// <inheritdoc />
        protected override void When(IDomainEvent @event)
        {
            switch (@event)
            {
                case BOMCreated_v1 e:
                    Id = e.AggregateId;
                    TenantId = e.TenantId;
                    Name = e.Name;
                    Description = e.Description;
                    FinishedGoodId = e.FinishedGoodId;
                    QuantityProduced = e.QuantityProduced;
                    BOMVersion = 1;
                    IsActive = true;
                    _components.Clear();
                    _components.AddRange(e.Components);
                    break;

                case BOMRevisionCreated_v1 e:
                    BOMVersion = e.NewVersion;
                    _components.Clear();
                    _components.AddRange(e.Components);
                    break;
            }
        }

        /// <inheritdoc />
        public override Snapshot? CreateSnapshot() => null;

        /// <inheritdoc />
        public override void RestoreFromSnapshot(Snapshot? snapshot) { }
    }
}
