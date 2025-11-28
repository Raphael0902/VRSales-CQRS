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
import React from 'react';
import { ChevronLeftIcon } from './icons/ChevronLeftIcon';
import { ChevronRightIcon } from './icons/ChevronRightIcon';

interface PrevNextNavProps {
  currentPage: number;
  totalPages: number;
  onPrev: () => void;
  onNext: () => void;
  disabled?: boolean;
  pages: string[];
}

export const Pagination: React.FC<PrevNextNavProps> = ({ currentPage, totalPages, onPrev, onNext, disabled, pages }) => {
  const isFirstPage = currentPage === 1;
  const isLastPage = currentPage === totalPages;

  const formatPageTitle = (filename: string): string => {
    if (!filename) return '';
    return filename
      .replace(/\.md$/, '')
      .replace(/^\d+-/, '')
      .replace(/-/g, ' ')
      .split(' ')
      .map(word => word.charAt(0).toUpperCase() + word.slice(1))
      .join(' ');
  };
  
  const prevPageTitle = !isFirstPage ? formatPageTitle(pages[currentPage - 2]) : '';
  const nextPageTitle = !isLastPage ? formatPageTitle(pages[currentPage]) : '';

  const linkClasses = "group p-4 border border-gray-700 rounded-lg hover:border-blue-500 hover:bg-gray-800 transition flex items-center justify-between";
  const disabledLinkClasses = "opacity-50 cursor-not-allowed";

  return (
    <div className={`mt-12 pt-8 border-t border-gray-700 grid gap-4 md:grid-cols-2 ${isFirstPage ? 'md:grid-cols-[1fr]' : ''} ${isLastPage ? 'md:grid-cols-[1fr]' : ''} ${!isFirstPage && !isLastPage ? 'md:grid-cols-2' : ''}`}>
      {!isFirstPage ? (
        <button 
          onClick={onPrev} 
          disabled={disabled}
          className={`${linkClasses} ${disabled ? disabledLinkClasses : ''}`}
          aria-label={`Página Anterior: ${prevPageTitle}`}
        >
          <ChevronLeftIcon className="w-5 h-5 mr-3 text-gray-400 group-hover:text-blue-400 transition" />
          <div className="text-right">
            <span className="text-xs text-gray-400 block">Anterior</span>
            <span className="font-semibold text-gray-200 group-hover:text-blue-400 transition">{prevPageTitle}</span>
          </div>
        </button>
      ) : <div className="hidden md:block"></div>}

      {!isLastPage ? (
         <button 
          onClick={onNext} 
          disabled={disabled}
          className={`${linkClasses} ${disabled ? disabledLinkClasses : ''} ${isFirstPage ? 'md:col-start-2' : ''}`}
          aria-label={`Próxima Página: ${nextPageTitle}`}
        >
          <div className="text-left">
            <span className="text-xs text-gray-400 block">Próxima</span>
            <span className="font-semibold text-gray-200 group-hover:text-blue-400 transition">{nextPageTitle}</span>
          </div>
          <ChevronRightIcon className="w-5 h-5 ml-3 text-gray-400 group-hover:text-blue-400 transition" />
        </button>
      ) : <div className="hidden md:block"></div>}
    </div>
  );
};