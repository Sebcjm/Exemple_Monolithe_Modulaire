# Exemple_Monolithe_Modulaire

## Ordre donné par ChatGPT dans la conception 

1. Cahier des charges
Définir les besoins et fonctionnalités.
Pour le test : 
- création de compte (stockage sans hashage pour le test seulement)
- connexion

2. Architecture
Identifier les modules métier.
Identity : comptes et authentification, on se concentre sur lui pour le test
catalogue : pour les produits
Orders : pour les commandes

3. MCD / MLD
Concevoir les données et leurs relations.
- Compte (id, nom, prenom, date de naissance, email, société)

4. Contrat API
Prévoir les routes, sans encore les coder.
ça ressemblerait à ça : 
- POST /api/register -> création de compte
- POST /api/login -> se connecter
- GET /api/auth/me -> récupérer infos compte connecté

5. Création du projet ASP.NET Core
Créer la solution et les projets C#.
dotnet new webapi --use-controllers -n ECommerce.Api

6. Création des entités
Définir les classes métier.
Pour le test, 1 seule entité : 
- Account (id, email, datecreation) -> pour le test, pas de hashage

7. Configuration de la base de données
Docker, PostgreSQL, EF Core et migrations.

8. Création des DTO
Définir les données échangées.

9. Création des repositories
Accéder aux données.

10. Création des services
Implémenter la logique métier.

11. Création des contrôleurs
Implémenter les routes API.

12. Injection de dépendances
Relier les différents éléments.

13. Lancement de l'API et tests Swagger
Vérifier que les routes fonctionnent.

14. Création du frontend Angular
Consommer les routes API.

## Cahier des charges

Faire un cahier des charges simple, je ne prévois pas de faire tt le projet, juste une version simplifiée avec une API pour donner la méthodologie
Cela concernera uniquement la création de compte et la connexion pour ce test.

### Monolithe Modulaire

Un monolithe modulaire : 1 seule application backend organisée en plsrs modules métiers.
Pour ce test : 1 seul module métier, c'est juste pour préparer les étapes de la création d'un monolithe modulaire.
- Module métier pour le test : Identity (création compte, connexion)


## Création de l'API 
dotnet new webapi --use-controllers -n ECommerce.Api


## Création du Frontend

Dans le dossier du projet : 
npm install -g @angular/cli
Puis ensuite : 
ng new frontend --routing --style=css --skip-git

### Création des composants

ng generate component features/auth/register
ng g s core/auth-api
ng g i features/auth/models/register-request

### Ajouter le projet à la solution

dotnet sln add ECommerce.Api/ECommerce.Api.csproj
dotnet new classlib -n ECommerce.Identity -o Modules/Identity
dotnet sln add Modules/Identity/ECommerce.Identity.csproj
dotnet add ECommerce.Api/ECommerce.Api.csproj reference Modules/Identity/ECommerce.Identity.csproj
dotnet build

### Configuration de la base de données 

docker run --name ecommerce-postgres-5433 -e POSTGRES_DB=ecommerce -e POSTGRES_USER=ecommerce -e POSTGRES_PASSWORD=test-local-uniquement -p 127.0.0.1:5433:5432 -v ecommerce-postgres-5433-data:/var/lib/postgresql/data -d postgres:17

on vérifie le lancement avec : docker logs ecommerce-postgres-5433

pour l'étape suivante, il faut avoir dotnet-ef installé : 
- pour vérifier qu'il est installé : 
dotnet ef --version
- pour l'installer : 
dotnet tool install --global dotnet-ef --version 10.0.0

depuis Backend pour garder la chaine de connexion dans les secrets de developpement : 
dotnet user-secrets init --project .\ECommerce.Api\ECommerce.Api.csproj
dotnet user-secrets set "ConnectionStrings:Identity" "Host=127.0.0.1;Port=5433;Database=ecommerce;Username=ecommerce;Password=test-local-uniquement" --project .\ECommerce.Api\ECommerce.Api.csproj

Créer table avec migration, depuis backend : 
- générer une migration, depuis backend lancer : 
dotnet ef migrations add InitialIdentity --project .\Modules\Identity\ECommerce.Identity.csproj --startup-project .\ECommerce.Api\ECommerce.Api.csproj --context IdentityDbContext --configuration Debug
- appliquer la migration : 
dotnet ef database update --project .\Modules\Identity\ECommerce.Identity.csproj --startup-project .\ECommerce.Api\ECommerce.Api.csproj --context IdentityDbContext --configuration Debug

### Création des entités et règles métier




# Résumé du fonctionnement

## Organisation générale : 
Formulaire Angular
       ↓
Service Angular : envoi de la requête HTTP
       ↓
Contrôleur API : réception de la requête
       ↓
Service Identity : création du compte
       ↓
EF Core et PostgreSQL : enregistrement

## Base de données avec Docker

PostgreSQL fonctionne avec conteneur ecommerce-postgres-5433
5433 : port utilisé par l'ordi
5432 : port utilisé par PostreSQL

vérifier que le docker fonctionne : docker ps
pour le lancer : docker start ecommerce-postgres-5433