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
Compte (id, nom, prenom, date de naissance, email, société)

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