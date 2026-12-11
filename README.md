# CoursePoursuiteGenerator

Générateur de tableaux de courses-poursuites en 10 rounds pour le jeu de rôle, en univers médiéval fantastique ou science-fiction.

## Lancer

    dotnet run --project src/CoursePoursuiteGenerator.Presentation

## Règles

L'écart est la distance entre fuyards et poursuivants.

- Joueurs en fuite : échec immédiat si l'écart tombe à 0 ; après 10 rounds, victoire si l'écart atteint le seuil.
- Joueurs poursuivants : victoire dès que l'écart tombe à 0 ; échec s'il reste de l'écart après 10 rounds.
- Réussite : gain de l'obstacle (+1 ou +2) ; réussite critique : un point de plus.
- Échec : selon l'obstacle, perte de 1, malus au test suivant (écart inchangé) ou fin de la poursuite.
- Échec critique : perte de 2, ou de 1 avec le malus ; fin de la poursuite sur un obstacle de ce type.

## Modifier les obstacles

Les tables sont dans `src/CoursePoursuiteGenerator.Application/Data` (`medfan.txt`, `sf.txt`).
Une ligne par obstacle sous une section de milieu :

    Obstacle | Test | gain | echec (ecart, malus ou fin)

Les tests automatiques attendent 12 obstacles par milieu ; l'application en demande au moins 10 parmi les milieux cochés.
