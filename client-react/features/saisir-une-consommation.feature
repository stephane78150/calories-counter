# language: fr
Fonctionnalité: Saisir et supprimer une consommation

  Scénario: Ajouter un aliment à un repas met la journée à jour
    Étant donné que je suis connecté
    Quand j'ouvre la journée du "2026-12-09"
    Et que je choisis le repas "Déjeuner"
    Et que je choisis l'aliment "Riz complet (sec)"
    Et que je saisis la quantité "150"
    Et que j'ajoute la consommation
    Alors je vois l'aliment "Riz complet (sec)" en "150 g" pour "525 kcal"
    Et je vois le repas "Déjeuner — 525 kcal"
    Et je vois le total du jour "525 kcal"

  Scénario: La quantité par défaut de chaque aliment remplit le champ
    Étant donné que je suis connecté
    Quand j'ouvre la journée du "2026-12-09"
    Alors je ne vois pas de champ de quantité
    Quand je choisis l'aliment "Riz complet (sec)"
    Alors le champ "Quantité (g)" contient "100"
    Quand je choisis l'aliment "Œuf dur"
    Alors le champ "Quantité (pièces)" contient "1"
    Quand je choisis l'aliment "Lait demi-écrémé (mug)"
    Alors le champ "Quantité (ml)" contient "250"

  Scénario: Le libellé de la quantité suit l'aliment choisi
    Étant donné que je suis connecté
    Quand j'ouvre la journée du "2026-12-09"
    Et que je choisis l'aliment "Œuf dur"
    Alors le champ de quantité s'appelle "Quantité (pièces)"
    Et que je choisis l'aliment "Riz complet (sec)"
    Alors le champ de quantité s'appelle "Quantité (g)"

  Scénario: Ajouter une boisson comptée en millilitres
    Étant donné que je suis connecté
    Quand j'ouvre la journée du "2026-12-09"
    Et que je choisis le repas "Petit-déjeuner"
    Et que je choisis l'aliment "Lait demi-écrémé (mug)"
    Alors le champ de quantité s'appelle "Quantité (ml)"
    Quand je saisis la quantité "250"
    Et que j'ajoute la consommation
    Alors je vois l'aliment "Lait demi-écrémé (mug)" en "250 ml" pour "121 kcal"

  Scénario: Supprimer une consommation depuis sa fiche la retire de la journée
    Étant donné que la journée du "2026-12-08" est enregistrée
    Et que je suis connecté
    Quand j'ouvre la journée du "2026-12-08"
    Et que je supprime l'aliment "Œuf dur"
    Alors je ne vois plus l'aliment "Œuf dur"
    Et je vois le total du jour "525 kcal"

  Scénario: La croix d'une fiche supprime la consommation au clavier
    Étant donné que la journée du "2026-12-08" est enregistrée
    Et que je suis connecté
    Quand j'ouvre la journée du "2026-12-08"
    Et que j'atteins au clavier le bouton "Supprimer" de la fiche "Œuf dur"
    Alors ce bouton montre qu'il a le focus
    Quand j'appuie sur Entrée
    Alors je ne vois plus l'aliment "Œuf dur"
    Et je vois le total du jour "525 kcal"

  Scénario: Une quantité refusée affiche son message et n'enregistre rien
    Étant donné que je suis connecté
    Quand j'ouvre la journée du "2026-12-09"
    Et que je choisis l'aliment "Riz complet (sec)"
    Et que je saisis la quantité "0"
    Et que j'ajoute la consommation
    Alors je vois l'erreur "La quantité doit être supérieure à 0 et au plus égale à 10000."
    Et je vois le total du jour "0 kcal"
