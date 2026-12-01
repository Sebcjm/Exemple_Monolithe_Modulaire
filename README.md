# Exemple_Monolithe_Modulaire

## Ordre donné par ChatGPT dans la conception 

1. Cahier des charges
Définir les besoins et fonctionnalités.

2. Architecture
Identifier les modules métier.

3. MCD / MLD
Concevoir les données et leurs relations.

4. Contrat API
Prévoir les routes, sans encore les coder.

5. Création du projet ASP.NET Core
Créer la solution et les projets C#.

6. Création des entités
Définir les classes métier.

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


