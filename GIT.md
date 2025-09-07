# GIT : La gestion du versionning

## Utilisation de base de git

### Intialiser un repository
```
git init
```

### Ajouter l'url du repository distant
```
git remote add origin git@github.com:vincent-simonin-fr/DIIAGE1-P1-SignalR-PoC.git
```

### Créer et pousser le premier commit 
```
git add .
git commit -m "Message expliquant le contenu du commit"
git push
```

### Créer une branche dev qui sera une copie de la branche actuelle
```
git checkout -b dev
```

### Mettre à jour la branche dev locale
```
git switch dev ou git checkout dev
git fetch
git pull
```

### Rebaser une branche feature sur la branche dev
Cela arrive lorsque la branche main à évoluer de 1 ou plusieurs commit et que vous souhaiter intégrer ces évolutions à la branche sur laquelle vous travailler.

On commence par mettre à jour la branche dev locale comme précédemment

```
git switch nomDeLaBrancheSurLaquelleVousTravailler
git rebase -i dev
```

L'option -i dans la ligne de commande indique que vous demander un rebase interactif. Ainsi git vous bascule dans le fichier de vos commit via un éditeur de texte, ça peut être Nano, Vim ou bien encore NeoVim.
Vous avez la possibilitité de pick, squash, reword, fixup chaque commit. Mais pour l'instant je vous conseille dans un premier temps d'enregistrer le fichier pour sortir de cette étape.

Ici deux possibilité :
- Soit il n'y pas de confit et votre rebase est terminé
- Soit il y a au moins un conflit et vous devez le résoudre avant de continuer le rebase

Une fois tous les conflits résolus
```
git rebase --continue
```

Si vous n'avez pas réussi à résoudre  tous les conflits vous avez la possibilité d'abandonner le rebase
```
git rebase --abort
```