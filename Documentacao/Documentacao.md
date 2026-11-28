
## 1. Documentação Base do Sistema (Especificação do MVP)

### Visão Geral do Produto

O sistema é uma rede social nichada voltada a entusiastas de música e colecionadores de mídias físicas. A plataforma apoia-se em três pilares fundamentais: **Comunidade** (avaliações, publicações e discussões musicais), **Colecionismo** (organização de acervos físicos como CDs e vinis) e **Descoberta e Comércio** (conexão entre usuários, artistas, acervos e lojas).

Além de servir como portfólio profissional e laboratório prático de arquitetura web, banco de dados, APIs e segurança, a base técnica já nasce estruturada para escalar como produto real ou fundamentar um Trabalho de Conclusão de Curso (TCC).

### Escopo Funcional do MVP (Primeira Versão)

Para evitar o risco de tentar construir todas as possibilidades simultaneamente e inviabilizar a entrega, o lançamento inicial deve focar no fluxo essencial de valor dividindo-se em 5 módulos:

* **Módulo 1 — Identidade e Segurança:** Sistema de cadastro, login, recuperação de acesso e controle de permissões/proteção de contas.


* **Módulo 2 — Perfil do Colecionador:** Página pessoal personalizável onde o usuário exibe seus artistas, álbuns e faixas favoritas, além de montar rankings próprios.


* **Módulo 3 — Catálogo e Avaliações (Core Letterboxd):** Base de dados de álbuns e artistas que permite aos usuários atribuir notas e escrever resenhas críticas.


* **Módulo 4 — Feed e Interações Sociais (Core Instagram):** Linha do tempo para postagem de opiniões, resenhas, fotos e vídeos ligados a músicas e álbuns, suportando interações de curtida, comentário e compartilhamento.


* **Módulo 5 — Gestão de Acervo e Listas:** Ferramenta para catalogar mídias físicas (CDs, vinis, DVDs, fitas cassete, entre outros) e separar o que o usuário já possui na coleção daquilo que deseja adquirir (*wishlist*).



### Backlog de Evolução (Pós-MVP)

Funcionalidades mapeadas que devem ficar fora do desenvolvimento inicial para não travar a primeira entrega:

* Criação de comunidades e fóruns por gênero ou interesse (ex: rock psicodélico).


* Cadastro de equipamentos de áudio (toca-discos, receivers, CD players) no perfil.


* Gamificação com rankings baseados no tamanho ou raridade das coleções.


* Perfis comerciais para lojas divulgarem/venderem discos e marcação de produtos em publicações para descoberta de onde comprar.



---

## 2. Diretrizes Técnicas e Arquitetura (Visão Macro)

Para alinhar a equipe sem engessar o desenvolvimento, estes são os pontos de decisão mais importantes utilizando o ecossistema **C#**:

* **Back-end e Linguagem:** **C# com ASP.NET Core (.NET 8 ou superior)** construindo uma **Web API RESTful**. É extremamente performático, possui tipagem forte e facilita a implementação nativa de autenticação (JWT / Identity) e documentação de endpoints.
* **Front-end (Decisão de Equipe):** Como a API será desacoplada, o time pode escolher entre **React (Next.js)** ou **Angular** (caso seus amigos dominem JavaScript/TypeScript), ou utilizar **Blazor** caso todos queiram programar 100% em C# também no front-end.
* **Arquitetura do Projeto:** Comecem com um **Monólito Modular** aliado aos princípios de **Clean Architecture** (ou *Vertical Slice Architecture*). Evitem microsserviços agora; um monólito bem dividido em módulos internos (*Identidade*, *Catálogo*, *Social*, *Acervo*) garante escalabilidade sem tornar o sistema complexo demais para manter e fazer deploy.


* **Banco de Dados:** **PostgreSQL** como banco relacional principal, utilizando **Entity Framework Core** para persistência e **Dapper** em consultas de leitura pesada (como a montagem do feed). No futuro, o **Redis** pode entrar para cachear sessões e contadores de curtidas.
* **Ponto de Atenção na Modelagem de Dados:** O maior segredo desse banco será separar a **Obra Abstrata** (o álbum em si, ex: *Heaven or Las Vegas*, onde ficam as notas e resenhas gerais) do **Item Físico/Edição** (CD, Vinil, Fita). Isso evita duplicidade de avaliações e organiza o acervo físico de forma limpa.


* **Estratégia para o Catálogo Musical (APIs Externas):** O documento aponta o cadastro manual de álbuns como um desafio técnico. Não deixem a integração externa apenas para o final: consumam desde cedo a API do **Spotify**, **MusicBrainz** ou **Discogs** (excelente para edições físicas e códigos de barras) para buscar capas, faixas e artistas automaticamente quando um usuário pesquisar um álbum.


* **Armazenamento de Mídia:** Fotos de coleções e vídeos do feed nunca devem ser salvos dentro do banco de dados. Utilizem serviços de Object Storage compatíveis com S3 (como **Cloudflare R2**, **AWS S3** ou **Supabase Storage**), salvando apenas a URL da imagem no PostgreSQL.



---

## 3. Ferramentas, Documentação e Gestão da Equipe

Para que um projeto entre amigos funcione com padrão profissional e não se perca no meio do caminho, estabeleçam o seguinte kit de ferramentas:

| Categoria | Ferramenta Recomendada | Como utilizar no projeto |
| --- | --- | --- |
| **Wiki e Documentação** | **Notion** ou **GitHub Wiki** | Centralizar regras de negócio, atas de reunião, escopo do MVP e *ADRs* (registro rápido do porquê escolheram tal tecnologia). |
| **Diagramas Técnicos** | **Excalidraw** / **dbdiagram.io** | Desenhar o fluxo de telas e o Diagrama Entidade-Relacionamento (DER) do banco de dados de forma colaborativa. |
| **Prototipação UI/UX** | **Figma** | Criar os *wireframes* das telas principais (Feed, Perfil, Estante de CDs/Vinis) antes de codificar o front-end. |
| **Gestão de Demandas** | **GitHub Projects** (Kanban) | Criar colunas (*Backlog*, *To Do*, *In Progress*, *Code Review*, *Done*) integradas diretamente às *Issues* e *Pull Requests* do código. |
| **Documentação de API** | **Scalar** ou **Swagger (OpenAPI)** | Gerado automaticamente pelo C# (.NET) para que quem estiver no front-end saiba exatamente como consumir cada rota. |

### Padrões de GitHub e Fluxo de Demandas

1. **Organização do Repositório:** Criem uma *Organization* gratuita no GitHub para o projeto, separando os repositórios (ou usando um *Monorepo* bem organizado com pastas `/backend`, `/frontend` e `/docs`).
2. **Fluxo de Branches (Git Flow Simplificado):** Protejam a branch `main` (produção) e a `develop` (homologação). Ninguém faz *push* direto nelas: toda demanda vira uma branch (`feat/login-jwt`, `feat/cadastro-colecao`) e exige um **Pull Request (PR)** revisado por pelo menos outro membro da equipe.
3. **Padronização de Commits:** Usem *Conventional Commits* (`feat:`, `fix:`, `docs:`, `refactor:`) para manter o histórico limpo e profissional (ótimo para avaliação acadêmica e portfólio).


4. **Divisão de Demandas:** Quebrem a sequência inicial sugerida no documento em *Sprints* semanais ou quinzenais, atribuindo tarefas claras (ex: enquanto um estrutura a autenticação e o banco base, outro desenha as telas no Figma ou cria o conector com a API externa de álbuns).



---

## 4. Próximos Passos Antes de Codificar (Checklist de Kick-off)

1. **Reunião de Alinhamento com os Devs:** Apresentar o escopo do MVP acima, mapear o que cada amigo sabe (quem vai focar mais em API C#, quem prefere Front-end/UI, quem gosta de Banco de Dados) e definir a disponibilidade semanal de cada um.
2. **Congelamento do MVP:** Concordar formalmente que lojas, equipamentos e comunidades ficarão para a versão 2.0.


3. **Rascunho das Telas e do Banco:** Desenhar o esboço visual das 4 telas principais (Login, Perfil/Estante, Página do Álbum, Feed) e validar a primeira versão das tabelas do banco.


4. **Setup do Ambiente:** Criar a organização no GitHub, configurar o quadro Kanban com as primeiras tarefas de autenticação e padronizar a versão do .NET SDK e do Docker (para subir o banco PostgreSQL localmente sem dor de cabeça na máquina de todos).

