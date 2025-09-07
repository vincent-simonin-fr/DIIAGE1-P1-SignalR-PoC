# PoC SignalR & Conception architecture Client/Serveur
## DIAAGE 1ère année - Projet 1

## Architecture Client/Serveur
Une architecture client-serveur est un modèle de communication réseau où les rôles sont clairement séparés entre deux types d'entités.

**Le client** est l'application ou le dispositif qui initie les requêtes et demande des services ou des ressources. Il peut s'agir d'un navigateur web, d'une application mobile, ou d'un logiciel sur ordinateur.

**Le serveur** est l'entité qui fournit les services, traite les requêtes et renvoie les réponses appropriées. Il héberge les ressources, les données ou les applications auxquelles les clients veulent accéder.

**Le fonctionnement** suit un principe simple : le client envoie une requête au serveur via le réseau, le serveur traite cette demande et renvoie une réponse au client.

**Les avantages** incluent la centralisation des ressources, la facilité de maintenance, la sécurité renforcée, et la possibilité de servir plusieurs clients simultanément.

**Les inconvénients** comprennent la dépendance au réseau, le risque de point de défaillance unique au niveau du serveur, et les potentiels goulots d'étranglement en cas de forte charge.

Cette architecture est omniprésente dans nos usages quotidiens : navigation web, emails, applications mobiles, jeux en ligne, ou encore services de streaming.

## Web Socket

**WebSocket** est un protocole de communication bidirectionnelle en temps réel, basé sur TCP, conçu pour maintenir une connexion persistante entre client et serveur

## Les 4 modes

### Point-à-Point
**1 client ↔ 1 serveur**  
Usage : Chat privé, notifications personnelles

### Broadcast  
**Serveur → Tous les clients**  
Usage : Alertes globales, flux d'actualités, prix temps réel

### Groupes/Channels
**Serveur ↔ Groupes de clients**  
Usage : Chat par équipe, jeux multijoueurs, dashboards

### Pub/Sub
**Souscription à des topics**  
Usage : Notifications par catégorie, architecture événementielle

## Choix rapide

| Besoin | Mode |
|--------|------|
| Communication privée | Point-à-Point |
| Diffusion générale | Broadcast |
| Communication par groupe | Groupes |
| Système par événements | Pub/Sub |

## SignaleR une solution qui simplifie l’ajout de fonctionnalités web en temps réel 

**SignalR** est une bibliothèque .NET développée par Microsoft qui simplifie l'ajout de fonctionnalités de communication temps réel aux applications.

**Le principe** consiste à établir une connexion persistante bidirectionnelle entre le client et le serveur, permettant l'envoi instantané de données dans les deux sens sans que le client ait besoin d'effectuer des requêtes répétées.

**Les protocoles supportés** incluent WebSockets (prioritaire), Server-Sent Events, et Long Polling. SignalR choisit automatiquement le meilleur protocole disponible selon les capacités du client et du serveur.

**Les fonctionnalités clés** comprennent la gestion automatique des connexions, la reconnexion automatique en cas de perte, le support des groupes d'utilisateurs entre autres.

**Les cas d'usage typiques** sont les applications de chat en temps réel, les notifications push, les tableaux de bord avec données live, les jeux multijoueurs, la collaboration en temps réel (comme les éditeurs partagés), et les mises à jour de statut instantanées.

**L'architecture** repose sur des "Hubs" côté serveur qui définissent les méthodes appelables par les clients, et des clients JavaScript, .NET, ou autres qui peuvent invoquer ces méthodes et recevoir des notifications.

## Cas d'usage

### WebSocket 🚀
- **Applications temps réel bidirectionnelles**
  - Chat en temps réel
  - Jeux multijoueurs
  - Collaboration simultanée (Google Docs)
  - Trading/finance en temps réel

### Server-Sent Events 📡
- **Notifications unidirectionnelles**
  - Flux d'actualités
  - Notifications push web
  - Mises à jour de statut
  - Dashboards de monitoring

### Polling 🔄
- **Cas simples avec mises à jour peu fréquentes**
  - Vérification d'emails
  - Synchronisation périodique
  - Applications legacy
  - Prototypage rapide
