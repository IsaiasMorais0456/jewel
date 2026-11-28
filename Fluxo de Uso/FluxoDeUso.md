    Start(["Início: Acesso à Plataforma"]) --> Auth{"Usuário Autenticado?"}
    
    Auth -- "Não" --> Register["Cadastro / Login de Conta"]
    Register --> InstUser[("Instância: User & AuthToken")]
    InstUser --> Home["Tela Inicial: Feed Principal"]
    
    Auth -- "Sim" --> Home

    %% Caminhos Principais a partir da Home
    Home --> NavProfile["Acessar Perfil Pessoal"]
    Home --> NavCatalog["Buscar Álbum / Artista"]
    Home --> NavFeed["Interagir ou Publicar no Feed"]

    %% 1. Fluxo de Perfil e Coleção
    NavProfile --> ProfileActions{"Ação no Perfil"}
    
    ProfileActions -- "Editar Destaques" --> EditFav["Definir Artistas, Álbuns, Músicas e Rankings"]
    EditFav --> InstRanking[("Instância: UserProfile & PersonalRanking")]

    ProfileActions -- "Gerenciar Acervo / Listas" --> AddMedia["Cadastrar Mídia Física ou Item Desejado"]
    AddMedia --> SearchAlbumForMedia["Vincular ao Álbum do Catálogo"]
    SearchAlbumForMedia --> SelectFormat["Selecionar Formato: CD, Vinil, DVD ou Fita"]
    SelectFormat --> ListType{"Qual o Status do Item?"}
    
    ListType -- "Já Possui na Coleção" --> InstCollection[("Instância: CollectionItem (Acervo Físico)")]
    ListType -- "Deseja Comprar" --> InstWishlist[("Instância: WishlistItem (Lista de Desejos)")]
    
    InstCollection --> OptionalPost{"Compartilhar Aquisição no Feed?"}
    OptionalPost -- "Sim (Anexar Foto do CD/Vinil)" --> CreatePost

    %% 2. Fluxo de Catálogo e Avaliação (Core Letterboxd)
    NavCatalog --> CheckCatalog{"Álbum Existe no Banco Local?"}
    CheckCatalog -- "Não" --> FetchAPI["Buscar Metadados em API Externa"]
    FetchAPI --> InstCatalog[("Instância: Artist & Album (Catálogo Global)")]
    CheckCatalog -- "Sim" --> AlbumPage["Página do Álbum"]
    InstCatalog --> AlbumPage

    AlbumPage --> RateAction["Atribuir Nota e Escrever Resenha"]
    RateAction --> InstReview[("Instância: AlbumReview & Rating")]
    InstReview --> AutoFeed["Exibir Resenha no Perfil e no Feed"]

    %% 3. Fluxo de Feed e Interação Social (Core Instagram)
    NavFeed --> FeedAction{"Ação Social"}
    FeedAction -- "Criar Publicação" --> CreatePost["Escrever Opinião + Anexar Foto/Vídeo"]
    CreatePost --> InstPost[("Instância: Post & PostMedia")]
    
    FeedAction -- "Interagir com Post Existente" --> Interact["Curtir / Comentar / Compartilhar"]
    Interact --> InstInteraction[("Instância: Like / Comment / Share")]