# language: fr
Fonctionnalité: Choisir entre le mode clair et le mode sombre

  Scénario: Par défaut, l'application est en mode clair
    Étant donné que je suis connecté
    Alors la page est en mode clair
    Et le bouton de thème propose "Activer le mode sombre"

  Scénario: Le bouton de thème passe l'application en mode sombre puis revient en mode clair
    Étant donné que je suis connecté
    Quand j'active le mode sombre
    Alors la page est en mode sombre
    Et le bouton de thème propose "Activer le mode clair"
    Quand j'active le mode clair
    Alors la page est en mode clair

  Scénario: L'application suit la préférence sombre du système
    Étant donné que mon système préfère le mode sombre
    Et que je suis connecté
    Alors la page est en mode sombre

  Scénario: Le choix n'est pas conservé après un rechargement
    Étant donné que je suis connecté
    Et que j'active le mode sombre
    Quand je recharge la page
    Alors la page est en mode clair
