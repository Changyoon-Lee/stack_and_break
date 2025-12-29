# 프리팹 생성 가이드

이 가이드는 Unity에서 필요한 프리팹들을 생성하는 방법을 안내합니다.

## 📁 폴더 구조

```
Assets/
├─ Prefabs/
│   ├─ Player/
│   │   └─ Player.prefab
│   ├─ Box/
│   │   └─ Box.prefab
│   ├─ Pet/
│   │   └─ Pet.prefab
│   ├─ Rewards/
│   │   └─ RewardDrop.prefab
│   └─ UI/
│       ├─ CardItem.prefab
│       ├─ WeaponItem.prefab
│       ├─ StoredCardItem.prefab
│       ├─ PetItem.prefab
│       ├─ RoomItem.prefab
│       └─ PlayerInfoItem.prefab
```

---

## 필요한 프리팹 목록 및 생성 방법

### 1. RewardDrop 프리팹
**위치**: `Assets/Prefabs/Rewards/RewardDrop.prefab`

**생성 방법**:
1. Unity에서 빈 GameObject 생성
2. 이름을 "RewardDrop"으로 변경
3. 다음 컴포넌트 추가:
   - `SpriteRenderer` (스프라이트는 나중에 할당)
   - `CircleCollider2D` (Is Trigger = true)
   - `Rigidbody2D` (Gravity Scale = 0.5, Drag = 2)
   - `RewardDrop` 스크립트
4. Prefabs/Rewards 폴더에 저장

**할당할 스프라이트**:
- Key Sprite: 열쇠 아이콘
- Weapon Sprite: 무기 아이콘
- Pet Sprite: 펫 아이콘

---

### 2. Pet 프리팹
**위치**: `Assets/Prefabs/Pet/Pet.prefab`

**생성 방법**:
1. Unity에서 빈 GameObject 생성
2. 이름을 "Pet"으로 변경
3. 다음 컴포넌트 추가:
   - `SpriteRenderer` (펫 스프라이트 할당)
   - `CircleCollider2D` (반경 = 0.5)
   - `PetController` 스크립트
4. Prefabs/Pet 폴더에 저장

**스크라이트**: 펫 모델 스프라이트

**PetManager에 할당 필요**:
- PetManager 컴포넌트의 "Pet Prefab" 필드에 이 프리팹 할당

---

### 3. Box 프리팹
**위치**: `Assets/Prefabs/Box/Box.prefab`

**생성 방법**:
1. Unity에서 빈 GameObject 생성
2. 이름을 "Box"로 변경
3. 다음 컴포넌트 추가:
   - `SpriteRenderer` (상자 스프라이트 할당)
   - `BoxCollider2D` (충돌 감지용)
   - `BoxController` 스크립트
   - `BoxTickHandler` 스크립트 (HP 재생용)
4. Prefabs/Box 폴더에 저장

**스프라이트**: 상자 모델 스프라이트

**BoxSpawner에 할당 필요**:
- BoxSpawner 컴포넌트의 "Box Prefab" 필드에 이 프리팹 할당

---

### 4. Player 프리팹
**위치**: `Assets/Prefabs/Player/Player.prefab`

**생성 방법**:
1. Unity에서 빈 GameObject 생성
2. 이름을 "Player"로 변경
3. 다음 컴포넌트 추가:
   - `SpriteRenderer` (플레이어 스프라이트 할당)
   - `CircleCollider2D` (반경 = 0.5)
   - `Rigidbody2D` (Gravity Scale = 0, Drag = 5)
   - `PlayerController` 스크립트
   - `PlayerStats` 스크립트
   - `AutoAttack` 스크립트
   - `WeaponController` 스크립트
   - `PlayerCardManager` 스크립트
4. Prefabs/Player 폴더에 저장

**스프라이트**: 플레이어 모델 스프라이트

**사용 위치**:
- 게임 시작 시 플레이어 스폰
- 매칭 완료 후 게임 씬에서 사용

---

### 5. UI 프리팹들

#### 5-1. CardItem 프리팹
**위치**: `Assets/Prefabs/UI/CardItem.prefab`

**생성 방법**:
1. Unity에서 UI > Button 생성
2. 이름을 "CardItem"으로 변경
3. 다음 UI 요소 추가:
   - Text (카드 이름)
   - Text (카드 설명)
   - Image (카드 아이콘)
4. `CardItemUI` 스크립트 추가
5. Prefabs/UI 폴더에 저장

#### 5-2. WeaponItem 프리팹
**위치**: `Assets/Prefabs/UI/WeaponItem.prefab`

**생성 방법**:
1. Unity에서 UI > Button 생성
2. 이름을 "WeaponItem"으로 변경
3. 다음 UI 요소 추가:
   - Text (무기 이름)
   - Text (무기 등급)
   - Image (무기 아이콘)
   - Button (장착 버튼)
   - GameObject (장착 표시)
4. `WeaponItemUI` 스크립트 추가
5. Prefabs/UI 폴더에 저장

#### 5-3. StoredCardItem 프리팹
**위치**: `Assets/Prefabs/UI/StoredCardItem.prefab`

**생성 방법**:
1. Unity에서 UI > Button 생성
2. 이름을 "StoredCardItem"으로 변경
3. 다음 UI 요소 추가:
   - Text (카드 이름)
   - Text (카드 설명)
   - Image (카드 아이콘)
   - Button (사용 버튼)
4. `StoredCardItemUI` 스크립트 추가
5. Prefabs/UI 폴더에 저장

#### 5-4. PetItem 프리팹
**위치**: `Assets/Prefabs/UI/PetItem.prefab`

**생성 방법**:
1. Unity에서 UI > Button 생성
2. 이름을 "PetItem"으로 변경
3. 다음 UI 요소 추가:
   - Text (펫 등급)
   - Text (펫 개수)
   - Text (합성 정보)
   - Image (펫 아이콘)
   - Button (스폰 버튼)
4. `PetItemUI` 스크립트 추가
5. Prefabs/UI 폴더에 저장

#### 5-5. RoomItem 프리팹
**위치**: `Assets/Prefabs/UI/RoomItem.prefab`

**생성 방법**:
1. Unity에서 UI > Button 생성
2. 이름을 "RoomItem"으로 변경
3. 다음 UI 요소 추가:
   - Text (방 이름)
   - Text (플레이어 수)
   - Text (방 ID)
   - Button (참여 버튼)
4. `RoomItemUI` 스크립트 추가
5. Prefabs/UI 폴더에 저장

#### 5-6. PlayerInfoItem 프리팹
**위치**: `Assets/Prefabs/UI/PlayerInfoItem.prefab`

**생성 방법**:
1. Unity에서 UI > Button 생성
2. 이름을 "PlayerInfoItem"으로 변경
3. 다음 UI 요소 추가:
   - Text (플레이어 이름)
   - Text (플레이어 레벨)
   - Text (무기 정보)
   - Text (공격력)
   - Button (관찰 버튼)
4. `PlayerInfoItemUI` 스크립트 추가
5. Prefabs/UI 폴더에 저장

---

### 1. MainMenu 씬 설정
**필요한 UI 요소**:
1. Canvas 생성
2. `MainMenuUI` 스크립트가 있는 GameObject
3. 다음 UI 요소들:
   - Play Button
   - Settings Button
   - Quit Button
   - Settings Panel
   - Loading Panel

### 2. Matching UI 설정 (MainMenu 씬에 통합 가능)
**필요한 UI 요소**:
1. `MatchingUI` 스크립트가 있는 GameObject
2. 다음 패널들:
   - Main Panel (방 생성/참여 버튼)
   - Create Room Panel
   - Room List Panel
   - Room Lobby Panel
3. RoomItem, PlayerInfoItem 프리팹 할당

### 3. Game 씬 (Main.unity) 설정
**필요한 UI 요소**:
1. Canvas 생성
2. `KeyUI` 스크립트가 있는 GameObject
   - Box Level Text
   - Key Count Text
   - Key Icon Image
3. `InventoryUI` 스크립트가 있는 GameObject
   - Inventory Panel
   - Weapon Tab
   - Card Tab
   - Pet Tab
   - 각 탭의 Container
4. `PlayerInfoUI` 스크립트가 있는 GameObject
   - Player Info Panel
   - Player List Container
5. `CardSelectionUI` 스크립트가 있는 GameObject
   - Card Selection Panel
   - 3개 슬롯 Container
   - CardItem 프리팹 할당

---

## 🎯 스크립트 할당 체크리스트

각 매니저 오브젝트에 프리팹을 할당해야 합니다:

### RewardManager 오브젝트
1. Hierarchy에 빈 GameObject 생성 → 이름: "RewardManager"
2. `RewardManager` 스크립트 추가
3. Inspector에서:
   - **Reward Drop Prefab** 필드에 `Prefabs/Rewards/RewardDrop.prefab` 할당

### PetManager 오브젝트
1. Hierarchy에 빈 GameObject 생성 → 이름: "PetManager"
2. `PetManager` 스크립트 추가
3. Inspector에서:
   - **Pet Prefab** 필드에 `Prefabs/Pet/Pet.prefab` 할당
   - Follow Distance: 2
   - Attack Range: 3

### BoxSpawner 오브젝트
1. Hierarchy에 빈 GameObject 생성 → 이름: "BoxSpawner"
2. `BoxSpawner` 스크립트 추가
3. Inspector에서:
   - **Box Prefab** 필드에 `Prefabs/Box/Box.prefab` 할당

### InventoryManager 오브젝트
1. Hierarchy에 빈 GameObject 생성 → 이름: "InventoryManager"
2. `InventoryManager` 스크립트 추가
3. 자동으로 작동 (프리팹 할당 불필요)

### PetInventory 오브젝트
1. Hierarchy에 빈 GameObject 생성 → 이름: "PetInventory"
2. `PetInventory` 스크립트 추가
3. 자동으로 작동 (프리팹 할당 불필요)

---

## 🎮 레이어 및 태그 설정

### 레이어 생성
1. Edit > Project Settings > Tags and Layers
2. 다음 레이어 추가:
   - Layer 6: "Player"
   - Layer 7: "Box"
   - Layer 8: "Boss"
   - Layer 9: "Pet"
   - Layer 10: "Reward"

### 태그 생성
1. 다음 태그 추가:
   - "Player"
   - "Box"
   - "Boss"
   - "Pet"

### LayerMask 설정
- `AutoAttack` 스크립트의 **Target Layer** 필드에 Box, Boss 레이어 선택

---

## ✅ 최종 체크리스트

프리팹 생성 후 확인할 사항:

- [ ] RewardDrop 프리팹 생성 및 RewardManager에 할당
- [ ] Pet 프리팹 생성 및 PetManager에 할당
- [ ] Box 프리팹 생성 및 BoxSpawner에 할당
- [ ] Player 프리팹 생성
- [ ] 모든 UI 프리팹 생성 (CardItem, WeaponItem, StoredCardItem, PetItem, RoomItem, PlayerInfoItem)
- [ ] 레이어 설정 완료
- [ ] 각 매니저 오브젝트에 프리팹 할당 완료
- [ ] UI 씬에 필요한 컴포넌트 배치 완료

---

## 📝 참고사항

1. **스프라이트는 나중에 추가 가능**: 프리팹 구조만 만들어두고 스프라이트는 나중에 할당해도 됩니다.
2. **UI 프리팹은 기본 구조만**: 버튼과 텍스트만 배치하고 스타일은 나중에 조정 가능합니다.
3. **프리팹 생성 순서**: 게임플레이 프리팹(Player, Box, Pet) → UI 프리팹 순서로 생성하는 것을 권장합니다.

