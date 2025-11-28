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
import React, { useMemo, useEffect, useRef } from 'react';

declare global {
  interface Window {
    marked: {
      parse(markdown: string): string;
    };
  }
}

interface NotebookPageProps {
  content: string;
}

export const NotebookPage: React.FC<NotebookPageProps> = ({ content }) => {
  const articleRef = useRef<HTMLDivElement>(null);
  
  const htmlContent = useMemo(() => {
    if (typeof window.marked?.parse === 'function') {
      return window.marked.parse(content);
    }
    return '<p>Erro: A biblioteca "marked" não está carregada.</p>';
  }, [content]);

  useEffect(() => {
    const article = articleRef.current;
    if (!article) return;

    const preElements = article.querySelectorAll('pre');
    const listeners: { el: HTMLElement, handler: () => void }[] = [];

    preElements.forEach((pre) => {
      // Evita adicionar o botão se ele já existir
      if (pre.parentElement?.classList.contains('code-block-wrapper')) {
        return;
      }

      const code = pre.querySelector('code');
      const lang = code?.className.replace('language-', '') || 'código';

      const wrapper = document.createElement('div');
      wrapper.className = 'code-block-wrapper relative group';
      
      const header = document.createElement('div');
      header.className = 'flex justify-between items-center bg-gray-900 text-gray-400 text-xs font-sans px-4 py-1.5 rounded-t-md border-b border-gray-700';
      
      const langLabel = document.createElement('span');
      langLabel.innerText = lang.charAt(0).toUpperCase() + lang.slice(1); // Capitalize
      
      const copyButton = document.createElement('button');
      copyButton.className = 'flex items-center gap-1.5 text-xs font-semibold opacity-60 group-hover:opacity-100 text-gray-300 hover:text-white transition-all';
      copyButton.innerHTML = `<svg xmlns="http://www.w3.org/2000/svg" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="9" y="9" width="13" height="13" rx="2" ry="2"></rect><path d="M5 15H4a2 2 0 0 1-2-2V4a2 2 0 0 1 2-2h9a2 2 0 0 1 2 2v1"></path></svg> Copiar`;
      
      header.appendChild(langLabel);
      header.appendChild(copyButton);

      pre.parentNode?.insertBefore(wrapper, pre);
      wrapper.appendChild(header);
      wrapper.appendChild(pre);
      
      pre.classList.add('rounded-t-none', 'mt-0');

      const copyHandler = () => {
        if (code) {
          navigator.clipboard.writeText(code.innerText).then(() => {
            copyButton.innerHTML = `<svg xmlns="http://www.w3.org/2000/svg" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="M20 6 9 17l-5-5"></path></svg> Copiado!`;
            setTimeout(() => {
              copyButton.innerHTML = `<svg xmlns="http://www.w3.org/2000/svg" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="9" y="9" width="13" height="13" rx="2" ry="2"></rect><path d="M5 15H4a2 2 0 0 1-2-2V4a2 2 0 0 1 2-2h9a2 2 0 0 1 2 2v1"></path></svg> Copiar`;
            }, 2000);
          });
        }
      };
      
      copyButton.addEventListener('click', copyHandler);
      listeners.push({ el: copyButton, handler: copyHandler });
    });

    // Função de limpeza para remover os listeners
    return () => {
      listeners.forEach(({ el, handler }) => {
        el.removeEventListener('click', handler);
      });
    };
  }, [htmlContent]);

  return (
    <article 
      ref={articleRef}
      className="prose prose-lg lg:prose-xl max-w-none prose-invert"
      dangerouslySetInnerHTML={{ __html: htmlContent }}
    />
  );
};