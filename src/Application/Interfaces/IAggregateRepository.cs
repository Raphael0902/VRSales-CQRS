/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 * Original File Author: Pedro Henrique (phkaiser13)
 *
 * License:
 *   Licensed under the Apache License, Version 2.0 (the "License");
 *   you may not use this file except in compliance with the License.
 *   You may obtain a copy of the License at:
 *       http://www.apache.org/licenses/LICENSE-2.0
 *   This software is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS
 *   OF ANY KIND, either express or implied. See the License for the specific language 
 *   governing permissions and limitations under the License.
 *
 * Distribution & Contribution:
 *   This project is open-source and contributions are welcome. Please visit 
 *   https://github.com/phkaiser13/Storia-LITE for documentation, issue tracking, and contribution guidelines.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System;
using System.Threading.Tasks;

using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Interfaces
{
    public interface IAggregateRepository<T> where T : AggregateRoot, new()
    {
        /// <summary>
        /// Carrega um agregado a partir do seu histórico de eventos.
        /// </summary>
        /// <param name="id">O ID do agregado.</param>
        /// <returns>A instância do agregado com seu estado reconstruído.</returns>
        Task<T?> GetByIdAsync(Guid id);

        /// <summary>
        /// Salva os eventos não comitados de um agregado no Event Store.
        /// </summary>
        /// <param name="aggregate">O agregado a ser salvo.</param>
        Task SaveAsync(T aggregate);

        /// <summary>
        /// Carrega o histórico de eventos de um agregado.
        /// </summary>
        /// <param name="id">O ID do agregado.</param>
        /// <returns>Uma coleção de eventos de domínio.</returns>
        Task<IEnumerable<StorIA.Core.Domain.Events.IDomainEvent>> GetEventHistoryAsync(Guid id);
    }
}
