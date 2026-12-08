# language: fr
Fonctionnalité: Voir une journée

  Scénario: Une journée enregistrée affiche son titre, ses repas, ses totaux et sa note
    Étant donné que la journée du "2026-12-08" est enregistrée
    Et que je suis connecté
    Quand j'ouvre la journée du "2026-12-08"
    Alors je vois le titre "mardi 8 décembre 2026"
    Et je vois le repas "Petit-déjeuner — 134 kcal"
    Et je vois l'aliment "Œuf dur" en "2 pièces" pour "134 kcal"
    Et je vois le total du jour "659 kcal"
    Et je vois la dépense sportive "900 kcal"
    Et je vois la note de faim "Fringale à 17h"

  Scénario: La fiche d'une consommation montre son illustration et ses valeurs
    Étant donné que la journée du "2026-12-08" est enregistrée
    Et que je suis connecté
    Quand j'ouvre la journée du "2026-12-08"
    Alors la fiche "Œuf dur" montre son illustration
    Et je vois l'aliment "Œuf dur" en "2 pièces" pour "134 kcal"
    Et le tableau de la fiche "Œuf dur" contient :
      | Protéines | Glucides | Lipides | Fibres |
      | 13,6 g    | 0,6 g    | 8,6 g   | 0,0 g  |

  Scénario: Un aliment sans illustration a un emplacement neutre sur sa fiche
    Étant donné que la journée du "2026-12-08" est enregistrée
    Et que je suis connecté
    Quand j'ouvre la journée du "2026-12-08"
    Alors la fiche "Riz complet (sec)" montre un emplacement sans illustration

  Scénario: Une consommation hors liste a un emplacement neutre sur sa fiche
    Étant donné qu'une consommation hors liste "Part de gâteau" est enregistrée le "2026-12-08"
    Et que je suis connecté
    Quand j'ouvre la journée du "2026-12-08"
    Alors la fiche "Part de gâteau" montre un emplacement sans illustration

  Scénario: Une journée sans rien enregistré affiche des repas vides et des totaux à zéro
    Étant donné que je suis connecté
    Quand j'ouvre la journée du "2026-12-09"
    Alors je vois le repas "Petit-déjeuner — 0 kcal"
    Et je vois le total du jour "0 kcal"

  Scénario: La page Journée affiche aujourd'hui par défaut
    Étant donné que je suis connecté
    Quand j'ouvre la page Journée
    Alors la date affichée est aujourd'hui

  Scénario: Changer la date affiche la journée choisie
    Étant donné que la journée du "2026-12-08" est enregistrée
    Et que je suis connecté
    Quand j'ouvre la page Journée
    Et que je choisis la date "2026-12-08"
    Alors je vois le titre "mardi 8 décembre 2026"
    Et je vois le repas "Petit-déjeuner — 134 kcal"
