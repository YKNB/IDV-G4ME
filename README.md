# IDV-G4ME
Projet Unity: AventureMan, un platformer 2D de type die-and-retry axe sur
l'evitement et le challenge. Le joueur progresse via un tutoriel puis 3
niveaux consecutifs, avec un retour au menu pour consulter les fruits
collectes.

## Gameplay
- Deplacement gauche/droite + saut
- Dash avec la touche C (invulnerable pendant l'action)
- Wall-jump

## Ennemis
- Rhinoceros: patrouillent en ligne droite, collision fatale
- Abeilles: suivent horizontalement et tirent des projectiles verticaux
- Chauves-souris: se declenchent a proximite, traversent les murs
- Troncs d'arbre: patrouillent puis tirent des projectiles horizontaux

## Objets et environnement
- Fruits (cerises, pommes, pasteques, kiwis, bananes) donnant des bonus
- Plateformes sticky, plateformes tombantes, pics, trophees

## Structure du projet
- Projet Unity dans `AventureMan/`
- Architecture type MVC par objet dans `Assets/Views` (Model, Controller, Prefab)
- Version Unity: 2022.3.0f1

## Documentation
- `Fiche_Projet_GAM4E.pdf`: description du jeu, mecanismes, ennemis, objets
- `presentationgame.pdf`: support de presentation du jeu

## Lancer le projet
1) Ouvrir `AventureMan/` dans Unity 2022.3.0f1
2) Ouvrir une scene et cliquer sur Play
