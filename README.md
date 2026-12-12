# Frameworks .NET (ASP.NET Core) — Travaux Pratiques

**Réalisé par :** Arij Chebbi (GL3/1 — INSAT)  
**Année universitaire :** 2026–2027

## Où trouver chaque TP ?

Ce dépôt est organisé par branches afin de séparer les travaux réalisés et validés en classe du projet complet du TP4 :

* **[Branche `tp1-tp2-tp3` — TP1, TP2 et TP3](https://github.com/arijchebbi-del/TP.Net/tree/tp1-tp2-tp3)**  
  Contient les travaux pratiques réalisés et validés en classe :
  * **TP1** : Prise en main d'ASP.NET Core MVC (Contrôleurs, Vues Razor, routage, modèles).
  * **TP2** : Persistance des données avec Entity Framework Core (`ApplicationDbContext`, relation 1–N `Movie`/`Genre`, migrations et opérations CRUD).
  * **TP3** : Comparaison de trois modes de persistance dans une même application :
    * Modélisation et configuration des relations 1–N (conventions et API Fluent, choix du `DeleteBehavior`) et alimentation par *seed data* (`HasData`).
    * Gestion de deux `DbContext` (`ApplicationDbContext` pour le catalogue et `RentalDbContext` pour les locations), deux bases de données et deux historiques de migrations.
    * Gestion de la non-atomicité inter-bases (concurrence optimiste et mécanismes de compensation).
    * Intégration d'une base NoSQL (**MongoDB**) pour les avis clients (`IReviewRepository`) et analyse des différences (schéma, relations, transactions, migrations).

* **[Branche `tp4` — TP4 (Solution complète + Compte rendu Q1 → Q11)](https://github.com/arijchebbi-del/TP.Net/tree/tp4)**  
  Contient la solution complète du TP4 et les réponses détaillées aux questions :
  * **Découplage en services et repositories** (dont un Repository générique `IGenericRepository<T>`) et écriture des requêtes LINQ (*dot notation*).
  * **Sécurisation avec ASP.NET Core Identity** : gestion des utilisateurs (`ApplicationUser`), des rôles (`Admin`, `Customer`) et des règles d'autorisation.
  * **Scénario complet intégré** : « un client connecté loue un film ».
  * **Compte rendu complet** : [`Compte_Rendu_TP4.pdf`](https://github.com/arijchebbi-del/TP.Net/blob/tp4/Compte_Rendu_TP4.pdf) contenant les réponses détaillées aux questions **Q1 à Q11**, l'analyse SQL et les captures de validation.

