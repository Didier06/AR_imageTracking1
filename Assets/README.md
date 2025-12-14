# Projet AR Image Tracking - Unity 6.3 avec AR Foundation

## 📋 Description du Projet

Projet de réalité augmentée utilisant **Unity 6.3** et **AR Foundation** pour le suivi d'images et l'affichage de modèles 3D animés.

## 🗂️ Structure du Projet

### Scripts (`Assets/Scripts/`)

#### ✅ Scripts Utilisés

- **`Rotationlente.cs`**
  - **Emplacement** : Attaché au GameObject `contener_A8` dans le prefab `FINAL_MODEL_A8-Port_Didier_O.prefab`
  - **Fonction** : Fait tourner l'objet AR autour de l'axe Y
  - **Vitesse par défaut** : 3°/seconde
  - **Contrôle** : Méthode `ToggleRotation()` pour activer/désactiver la rotation
  - **Utilisation** : Peut être contrôlée par un bouton UI

- **`ImageTrackingHandler.cs`**
  - **Fonction** : Gère la détection d'images et l'instanciation de prefabs
  - **Requis** : Composant `ARTrackedImageManager`
  - **Configuration** : Liste de prefabs associés aux images de référence
  - **États gérés** :
    - `added` : Nouvelle image détectée
    - `updated` : Mise à jour de la position/rotation
    - `removed` : Image perdue

- **`ImageTrackingVisibilityManager.cs`**
  - **Fonction** : Gère la visibilité des objets AR en fonction du tracking
  - **Configuration** : `prefabToInstantiate` - prefab à afficher sur l'image
  - **Rotation intégrée** : Inclut une rotation à 20°/seconde
  - **Gestion du tracking** :
    - Active l'objet quand `TrackingState.Tracking`
    - Désactive quand `TrackingState.Limited` ou `None`

#### ⚠️ Scripts Non Utilisés

- **`SuiviImageAvecRotation.cs`**
  - Script de backup pour suivi d'image avec rotation
  - Délai avant disparition configurable
  - Non attaché actuellement

### Prefabs (`Assets/Models/Prefabs/`)

- **`FINAL_MODEL_A8-Port_Didier_O.prefab`**
  - **Modèle** : Mitsubishi Lancer Evolution X Anniversary Edition
  - **Échelle** : 5x (uniformément)
  - **Position Y** : -0.15
  - **Script attaché** : `Rotationlente.cs` sur le GameObject `contener_A8`
  - **Référencé par** : ARTrackedImageManager dans la scène principale

### Animations (`Assets/Animations/`)

- **`FINAL_MODEL_A8.controller`**
  - Animator Controller pour le modèle 3D
  - État par défaut : "mitsubishi"

- **`mitsubishi.anim`**
  - Clip d'animation (actuellement vide)
  - Loop activé

### Scènes (`Assets/Scenes/`)

- **`SampleScene-Port_Didier_O.unity`**
  - Scène principale AR
  - **GameObjects principaux** :
    - `XR Origin` : Origine AR avec ARTrackedImageManager
    - `AR Session` : Session AR active
    - `Main Camera` : Caméra AR avec composants nécessaires
    - `Directional Light` : Éclairage de la scène

## 🔧 Configuration AR Foundation

### AR Tracked Image Manager

**Emplacement** : GameObject `XR Origin` dans la scène principale

**Configuration** :
- **Image Library** : `ReferenceImageLibrary-Port_Didier_O`
- **Tracked Image Prefab** : `FINAL_MODEL_A8-Port_Didier_O.prefab`
- **Max Number of Moving Images** : 1

### Bibliothèque d'Images de Référence

**Fichier** : `ReferenceImageLibrary-Port_Didier_O`
- Contient les images à tracker
- Format recommandé : Images haute résolution, bon contraste

## 🎮 Fonctionnement

1. **Démarrage de l'application** :
   - AR Foundation initialise la caméra
   - ARTrackedImageManager commence à chercher les images de référence

2. **Détection d'image** :
   - Quand une image est détectée, le prefab `FINAL_MODEL_A8` est instancié
   - Le script `Rotationlente` démarre la rotation automatique à 3°/s

3. **Tracking continu** :
   - Le modèle 3D suit la position et rotation de l'image
   - Si l'image est perdue, l'objet est désactivé

4. **Rotation** :
   - Rotation continue autour de l'axe Y
   - Peut être activée/désactivée via `ToggleRotation()`

## 📱 Plateformes Supportées

- **Android** : ARCore
- **iOS** : ARKit
- **Unity Editor** : XR Simulation pour tests

## 🛠️ Paramètres Modifiables

### Vitesse de Rotation

Dans `Rotationlente.cs` :
```csharp
public float rotationSpeed = 3.0f; // degrés/seconde
```

### Échelle du Modèle

Dans le prefab `FINAL_MODEL_A8-Port_Didier_O` :
- GameObject racine → Transform → Scale : (5, 5, 5)

### Position Verticale

Dans le prefab `FINAL_MODEL_A8-Port_Didier_O` :
- GameObject racine → Transform → Position Y : -0.15

## 📝 Notes Importantes

1. **Script de rotation actif** : C'est bien `Rotationlente.cs` qui gère la rotation, attaché au conteneur du prefab
2. **Scripts inutilisés** : `SuiviImageAvecRotation.cs` et la rotation dans `ImageTrackingVisibilityManager.cs` ne sont pas utilisés actuellement
3. **Optimisation** : Un seul script de rotation est nécessaire, les autres peuvent être supprimés si non utilisés

## 🚀 Pour Démarrer

1. Ouvrir la scène `SampleScene-Port_Didier_O.unity`
2. Vérifier que la bibliothèque d'images de référence est configurée
3. Build pour Android ou iOS
4. Scanner l'image de référence avec l'appareil

## 📚 Ressources

- [Documentation AR Foundation](https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@latest)
- [Image Tracking Guide](https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@latest/manual/features/image-tracking.html)

---

**Version Unity** : 6.3  
**AR Foundation** : Dernière version compatible  
**Dernière mise à jour** : 14 décembre 2025
