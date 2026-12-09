# language: fr
Fonctionnalité: Se connecter au compteur de calories

  Scénario: Se connecter avec le bon mot de passe ouvre la page du jour
    Étant donné que j'ouvre la page de connexion
    Quand je saisis le mot de passe "local-test-only"
    Et je me connecte
    Alors je vois les liens de navigation "Journée" et "Historique"

  Scénario: Un mauvais mot de passe affiche une erreur et reste sur la page de connexion
    Étant donné que j'ouvre la page de connexion
    Quand je saisis le mot de passe "pas-le-bon-mot-de-passe"
    Et je me connecte
    Alors je vois l'erreur "Mot de passe incorrect."
    Et je suis sur la page de connexion

  Scénario: Se déconnecter revient à la page de connexion
    Étant donné que je suis connecté
    Quand je me déconnecte
    Alors je suis sur la page de connexion

  Scénario: Recharger la page garde la session ouverte
    Étant donné que je suis connecté
    Quand je recharge la page
    Alors je vois les liens de navigation "Journée" et "Historique"

  Scénario: Une session expirée renvoie à la page de connexion
    Étant donné que je suis connecté
    Quand ma session expire
    Et je recharge la page
    Alors je suis sur la page de connexion

  Scénario: Ouvrir l'application sans session affiche la page de connexion
    Étant donné que je ne suis pas connecté
    Quand j'ouvre l'application
    Alors je suis sur la page de connexion
