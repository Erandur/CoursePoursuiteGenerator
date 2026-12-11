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

## Obstacles déjà joués

Un obstacle compte comme joué dès qu'un résultat est saisi, ou quand le tableau est copié. Les obstacles jamais joués sortent en premier, puis les plus anciens. L'historique est dans `%AppData%\CoursePoursuiteGenerator\historique.txt` ; supprime ce fichier pour repartir de zéro.

## Modifier les obstacles

Les tables sont dans `src/CoursePoursuiteGenerator.Application/Data` (`medfan.txt`, `sf.txt`).
Chaque section `[Nom du milieu]` crée une case à cocher dans l'univers du fichier. Une ligne par obstacle sous la section :

    Obstacle | Test | gain | echec (ecart, malus ou fin)

Pour créer un milieu, ajoute une section. L'application demande au moins 10 obstacles parmi les milieux cochés, et les tests au moins 10 par milieu. Évite deux titres identiques dans un même fichier.

## Version

La version est définie dans `Directory.Build.props` (`Version`, `AssemblyVersion`, `FileVersion`). Change les trois valeurs avant de publier ; l'application l'affiche en bas de la barre latérale.

## Version portable

    dotnet publish src/CoursePoursuiteGenerator.Presentation -p:PublishProfile=Portable

La commande produit `publish/CoursePoursuiteGenerator` : un exécutable autonome pour Windows 64 bits (.NET inclus, rien à installer) et son dossier `Data`. Copier le dossier complet suffit. Le profil `Portable` est aussi proposé par l'écran « Publier » de Visual Studio. Le dossier `publish/` n'est pas versionné.

Une nouvelle publication peut remplacer les tables du dossier `publish` : fais les modifications durables dans les fichiers sources.
