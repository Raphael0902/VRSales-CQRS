# Makefile universal para limpar pastas de build

# Lista de diretórios a limpar
CLEAN_DIRS := obj dist bin

# Detecta se está no Windows (PowerShell) ou Unix (POSIX)
UNAME_S := $(shell uname -s 2>/dev/null || echo Windows)

.PHONY: rclean

rclean: #real clean> better clean over dotnet clean and better workstation setup.
ifeq ($(UNAME_S),Windows)
	@echo "Rodando limpeza no Windows (PowerShell)"
	@for %%d in ($(CLEAN_DIRS)) do if exist %%d rd /s /q %%d
else
	@echo "Rodando limpeza no Unix (POSIX)"
	@for dir in $(CLEAN_DIRS); do \
		if [ -d "$$dir" ]; then \
			echo "Removendo $$dir"; \
			rm -rf "$$dir"; \
		fi; \
	done
endif
