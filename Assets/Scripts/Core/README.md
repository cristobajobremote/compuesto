# Compuesto - Proyecto Unity Mobile

## Configuración Requerida

### Unity Version
- Unity 2022.3 LTS o Unity 2023.3 LTS
- Universal Render Pipeline (URP)

### Packages Recomendados
1. **Input System** (requerido para input moderno)
2. **Cinemachine** (para cámaras)
3. **Addressables** (para gestión de assets)
4. **Post Processing** (efectos visuales)
5. **ProBuilder** (modelado básico)

### Instalación de Packages
```
Window > Package Manager > + > Add package by name
```
- `com.unity.inputsystem`
- `com.unity.cinemachine`
- `com.unity.addressables`
- `com.unity.postprocessing`
- `com.unity.probuilder`

## Estructura del Proyecto

### Scripts Core
- `ServiceLocator`: Registro de servicios
- `GameManager`: Estado del juego
- `GameInstaller`: Inicialización de servicios
- `ObjectPool`: Pooling de objetos
- `PhysicsUtil`: Utilidades de física sin GC

### Scripts Systems
- `InputManager`: Gestión unificada de input
- `EnergyService`: Sistema de energía
- `AudioService`: Sistema de audio
- `SaveService`: Guardado local
- `AddressableManager`: Gestión de assets

### Scripts Player
- `PlayerStats`: Configuración del jugador (SO)
- `PlayerMotor`: Movimiento del jugador
- `PlayerController`: Control del jugador

### Scripts Weapons
- `Weapon`: Sistema de armas
- `Projectile`: Proyectiles con pooling
- `WeaponConfig`: Configuración de armas (SO)

### Scripts UI
- `VirtualJoystick`: Joystick virtual para mobile
- `MobileUI`: UI mobile con botones
- `HUDController`: HUD del juego

### Scripts AI
- `SimpleAIController`: IA básica

## Configuración Inicial

### 1. Configurar URP
- Project Settings > Graphics > Scriptable Render Pipeline Settings
- Asignar URP Asset

### 2. Configurar Input System
- Project Settings > Player > Other Settings > Active Input Handling
- Seleccionar "Both" o "Input System Package"

### 3. Configurar Addressables (opcional)
- Window > Asset Management > Addressables > Groups
- Crear grupo "Default Local Group"

### 4. Configurar Build Settings
- File > Build Settings
- Platform: Android/iOS
- Scripting Backend: IL2CPP
- Target Architectures: ARM64

## Uso Básico

### 1. Crear Escena Principal
```
- GameObject "GameManager" + GameManager.cs
- GameObject "GameInstaller" + GameInstaller.cs
- GameObject "InputManager" + InputManager.cs
- GameObject "AudioService" + AudioService.cs
```

### 2. Configurar Player
```
- GameObject "Player" + PlayerController.cs + PlayerMotor.cs
- GameObject "Weapon" + Weapon.cs
- GameObject "ProjectilePool" + ObjectPool.cs
```

### 3. Configurar UI
```
- Canvas con MobileUI.cs
- VirtualJoystick para movimiento
- Botones para acciones
```

## Testing

### EditMode Tests
- `TestEnergyService`: Pruebas del sistema de energía
- `TestServiceLocator`: Pruebas del localizador de servicios
- `TestSaveService`: Pruebas del sistema de guardado

### PlayMode Tests
- `TestObjectPool`: Pruebas del pool de objetos
- `TestWeaponSystem`: Pruebas del sistema de armas

## Optimizaciones Mobile

### Rendimiento
- Object pooling para proyectiles y FX
- Sin asignaciones en Update/FixedUpdate
- Cache de referencias de Transform
- Raycast sin allocs

### Memoria
- Addressables para carga dinámica
- ScriptableObjects para configuración
- Gestión de assets por escena

## Servicios Opcionales

### Unity Gaming Services
- Analytics
- In-App Purchases
- Cloud Save
- Multiplayer

### Firebase
- Analytics
- Crashlytics
- Remote Config
- Cloud Messaging

## Troubleshooting

### Input System no funciona
- Verificar que el package esté instalado
- Verificar Active Input Handling en Player Settings
- Crear Input Actions Asset

### URP no funciona
- Verificar que URP Asset esté asignado en Graphics Settings
- Verificar que materiales usen URP Shaders

### Tests fallan
- Verificar que Test Framework esté instalado
- Verificar referencias en asmdefs
- Ejecutar tests desde Test Runner 