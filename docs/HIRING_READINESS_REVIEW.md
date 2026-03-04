# FleetApp — Hiring Readiness Review

## Pontos fortes

- Arquitetura em camadas (`Api`, `Application`, `Core`, `Infrastructure`) com responsabilidades bem separadas.
- Cobertura de testes unitários e de endpoints na pasta `tests/`.
- Uso de validação com FluentValidation e respostas padronizadas para erros.
- Projeto pronto para execução local e com Docker.

## Pontos que normalmente pesam em recrutamento

1. **Evidência automática de qualidade (CI/CD)**
   - Sem pipeline público, o recrutador não vê rapidamente se build/test passam de forma repetível.

2. **Evidência de requisitos não funcionais**
   - Falta destacar claramente no README decisões como tratamento de erros, observabilidade e trade-offs.

3. **Narrativa de produto no README**
   - Muitos recrutadores técnicos gastam menos de 5 minutos no primeiro filtro.
   - Um resumo curto do problema, decisões e limitações ajuda muito nessa etapa.

## Melhorias recomendadas (curto prazo)

- Adicionar badge e link de execução de pipeline no README.
- Incluir seção "Architecture Decisions" com 3-5 escolhas e justificativas.
- Incluir seção "Known Limitations / Next Steps" para demonstrar maturidade técnica.
- Publicar a API em ambiente gratuito (ex.: Render/Fly) para facilitar avaliação rápida.

## O que foi adicionado neste repositório

- Workflow de CI em `.github/workflows/ci.yml` para validar `restore`, `build` e `test` em push/PR.


## Quando a vaga é sênior (sem overengineering)

Para vaga sênior, o diferencial normalmente não é criar muita camada extra, e sim mostrar clareza sobre:

- **trade-offs** (o que foi simplificado e por quê)
- **operação** (healthcheck, logs, observabilidade básica)
- **qualidade contínua** (CI reproduzível)
- **evolução planejada** (next steps priorizados)

Neste repositório, o objetivo é manter simplicidade com esses sinais explícitos.

