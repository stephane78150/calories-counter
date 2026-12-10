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
