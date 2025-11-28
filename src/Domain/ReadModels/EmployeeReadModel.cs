/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StorIA.Core.Domain.ReadModels
{
    /// <summary>
    /// A denormalized read model representing an employee.
    /// </summary>
    [Table("EmployeeReadModel")]
    public class EmployeeReadModel
    {
        /// <summary>
        /// Gets or sets the unique identifier of the employee.
        /// </summary>
        [Key]
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the tenant identifier.
        /// </summary>
        public Guid TenantId { get; set; }

        /// <summary>
        /// Gets or sets the employee's first name.
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the employee's last name.
        /// </summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Gets the employee's full name.
        /// </summary>
        public string FullName => $"{FirstName} {LastName}";

        /// <summary>
        /// Gets or sets the employee's email address.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the employee's job title or position.
        /// </summary>
        public string Position { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the employee's current salary.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Salary { get; set; }

        /// <summary>
        /// Gets or sets the date the employee was hired.
        /// </summary>
        public DateTime HireDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the employee is currently active.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when the employee record was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when the employee record was last updated.
        /// </summary>
        public DateTime UpdatedAt { get; set; }
    }
}
