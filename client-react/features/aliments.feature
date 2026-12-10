# language: fr
Fonctionnalité: Gérer les aliments

  Scénario: La page Aliments liste les aliments avec leur unité et leurs valeurs
    Étant donné que je suis connecté
    Quand j'ouvre la page des aliments
    Alors la ligne de l'aliment "Œuf dur" contient "pièce", "67 kcal", "6,8 g", "0,3 g", "4,3 g" et "0 g"
    Et la ligne de l'aliment "Riz complet (sec)" contient "g", "350 kcal", "7 g", "71,4 g", "2,8 g" et "5 g"
    Et la ligne de l'aliment "Lait demi-écrémé (mug)" contient "ml", "250 ml" et "48,4 kcal"

  Scénario: Le lien « Aliments » de la navigation ouvre la page
    Étant donné que je suis connecté
    Quand j'ouvre la journée du "2026-12-09"
    Et que je clique sur le lien "Aliments" de la navigation
    Alors je vois le titre "Aliments"

  Scénario: Un aliment ajouté apparaît dans la liste et dans la saisie de la journée
    Étant donné que je suis connecté
    Quand j'ouvre la page des aliments
    Et que j'ajoute l'aliment "Skyr nature" en "g" avec la quantité par défaut "150" et les valeurs "60", "11", "4", "0,2" et "0"
    Alors la ligne de l'aliment "Skyr nature" contient "g", "150 g" et "60 kcal"
    Quand j'ouvre la journée du "2026-12-09"
    Et que je choisis l'aliment "Skyr nature"
    Alors le champ "Quantité (g)" contient "150"

  Scénario: Un nom déjà pris est refusé
    Étant donné que je suis connecté
    Quand j'ouvre la page des aliments
    Et que j'ajoute l'aliment "Œuf dur" en "piece" avec la quantité par défaut "1" et les valeurs "67", "6,8", "0,3", "4,3" et "0"
    Alors je vois l'erreur "Un aliment porte déjà ce nom."

  Scénario: Une valeur refusée affiche le message de l'API et n'ajoute rien
    Étant donné que je suis connecté
    Quand j'ouvre la page des aliments
    Et que j'ajoute l'aliment "Skyr nature" en "g" avec la quantité par défaut "150" et les valeurs "-1", "0", "0", "0" et "0"
    Alors je vois l'erreur "Les valeurs nutritionnelles doivent être comprises entre 0 et 10000."
    Et il n'y a pas de ligne pour l'aliment "Skyr nature"

  Scénario: Supprimer un aliment demande une confirmation puis le retire de la liste et de la saisie
    Étant donné que la journée du "2026-12-08" est enregistrée
    Et que je suis connecté
    Quand j'ouvre la page des aliments
    Et que je supprime l'aliment "Œuf dur" de la liste en acceptant la confirmation
    Alors la confirmation demandée est "Supprimer « Œuf dur » ? Ses consommations seront aussi supprimées."
    Et il n'y a pas de ligne pour l'aliment "Œuf dur"
    Quand j'ouvre la journée du "2026-12-08"
    Alors je ne vois plus l'aliment "Œuf dur"
    Et je vois le total du jour "525 kcal"
    Quand j'ouvre l'historique
    Alors la journée "mar. 08/12/2026" a "525 kcal" absorbées, "900 kcal" de dépense sportive et la note "Fringale à 17h"

  Scénario: Refuser la confirmation garde l'aliment
    Étant donné que je suis connecté
    Quand j'ouvre la page des aliments
    Et que je supprime l'aliment "Œuf dur" de la liste en refusant la confirmation
    Alors la ligne de l'aliment "Œuf dur" contient "pièce", "1 pièce" et "67 kcal"

  Scénario: Modifier un aliment remplit le formulaire de ses valeurs actuelles
    Étant donné que je suis connecté
    Quand j'ouvre la page des aliments
    Et que je modifie l'aliment "Œuf dur"
    Alors le champ "Calories (kcal)" du formulaire contient "67"
    Et le champ "Quantité par défaut" du formulaire contient "1"

  Scénario: Modifier un aliment garde ses consommations et change les totaux d'une journée enregistrée
    Étant donné que la journée du "2026-12-08" est enregistrée
    Et que je suis connecté
    Quand j'ouvre la page des aliments
    Et que je modifie l'aliment "Œuf dur"
    Et que j'enregistre "100" dans le champ "Calories (kcal)" du formulaire
    Et que j'enregistre la modification
    Alors la ligne de l'aliment "Œuf dur" contient "pièce", "1 pièce" et "100 kcal"
    Quand j'ouvre la journée du "2026-12-08"
    Alors je vois l'aliment "Œuf dur" en "2 pièces" pour "200 kcal"
    Et je vois le total du jour "725 kcal"
    Quand j'ouvre l'historique
    Alors la journée "mar. 08/12/2026" a "725 kcal" absorbées, "900 kcal" de dépense sportive et la note "Fringale à 17h"

  Scénario: Une valeur refusée à la modification affiche le message de l'API
    Étant donné que je suis connecté
    Quand j'ouvre la page des aliments
    Et que je modifie l'aliment "Œuf dur"
    Et que j'enregistre "-3" dans le champ "Calories (kcal)" du formulaire
    Et que j'enregistre la modification
    Alors je vois l'erreur "Les valeurs nutritionnelles doivent être comprises entre 0 et 10000."
