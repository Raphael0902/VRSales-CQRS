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
using System.Threading;
using System.Threading.Tasks;

using AutoMapper;
using MediatR;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Queries;

namespace StorIA.Core.Application.Handlers
{
    /// <summary>
    /// Handles the <see cref="GetItemByIdQuery"/> to retrieve a single item.
    /// </summary>
    public class GetItemByIdQueryHandler : IRequestHandler<GetItemByIdQuery, ItemDto?>
    {
        private readonly IItemReadModelRepository _itemReadModelRepository;
        private readonly IMapper _mapper;

        public GetItemByIdQueryHandler(IItemReadModelRepository itemReadModelRepository, IMapper mapper)
        {
            _itemReadModelRepository = itemReadModelRepository;
            _mapper = mapper;
        }

        /// <summary>
        /// Executes the query to get an item by its ID from the read model.
        /// </summary>
        /// <param name="query">The query containing the item ID.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>An <see cref="ItemDto"/> if found; otherwise, null.</returns>
        public async Task<ItemDto?> Handle(GetItemByIdQuery query, CancellationToken cancellationToken)
        {
            var itemReadModel = await _itemReadModelRepository.GetByIdAsync(query.Id);
            if (itemReadModel == null)
            {
                return null;
            }

            return _mapper.Map<ItemDto>(itemReadModel);
        }
    }
}
