# language: fr
Fonctionnalité: Saisir l'activité et la note de faim

  Scénario: L'activité enregistrée met à jour la dépense sportive
    Étant donné que je suis connecté
    Quand j'ouvre la journée du "2026-12-09"
    Et que je saisis "60" dans le champ "Natation (minutes)"
    Et que je saisis "10000" dans le champ "Pas"
    Alors je vois la dépense sportive "900 kcal"

  Scénario: Une valeur refusée affiche son message et n'enregistre rien
    Étant donné que je suis connecté
    Quand j'ouvre la journée du "2026-12-09"
    Et que je saisis "1441" dans le champ "Natation (minutes)"
    Alors je vois l'erreur "Les minutes de natation doivent être comprises entre 0 et 1440."
    Et je vois la dépense sportive "0 kcal"

  Scénario: La note de faim est enregistrée en quittant le champ
    Étant donné que je suis connecté
    Quand j'ouvre la journée du "2026-12-09"
    Et que je saisis la note de faim "Fringale à 17h"
    Et que je recharge la page
    Alors je vois la note de faim "Fringale à 17h"
