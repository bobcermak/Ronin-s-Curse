# Ronin’s Curse: The Blood Oath ⚔️

![Menu](./menu.PNG) ![Gameplay](./gameplay.PNG) ![Lose](./lose.PNG)

**Ronin’s Curse** je 2D Top-Down akční hra vytvořená v enginu Unity. Hráč se ujímá role prokletého samuraje v nekompromisním souboji s časem a hladem po přežití.

---

## ⚔️ Herní Koncept a Mechaniky

* **Blood Decay (Kletba):** Samurajovi neustále ubývá životní energie (každé 3 vteřiny -1 HP). Jedinou cestou k přežití je rychlý postup hrou.
* **Cíl mise:** Pro zlomení kletby musí hráč v aréně posbírat **20 krvavých mincí**.
* **Persistence:** Hra plně podporuje ukládání postupu (jméno, mince, HP, pozice). Tlačítko **Pokračovat** vás vrátí do středu akce.

---

## 🎮 Ovládání

| Akce | Klávesa |
| :--- | :--- |
| **Pohyb** | Šipky / W, A, S, D |
| **Útok (Nůž)** | Mezerník (Space) / OnAttack |
| **Menu / Pauza** | Escape |
| **Feedback** | Hover efekty na tlačítkách + Zvuková odezva |

---

## 🛠️ Použité Technologie

* **New Input System:** Moderní správa ovládání pro maximální responzivitu.
* **Save Manager:** Vlastní systém ukládání dat přes `PlayerPrefs` vázaný na jméno hráče.
* **Audio System:** Implementace zvukových efektů (bodnutí, mince, UI) a hudby na pozadí s plynulým přechodem.
* **UI Interaktivita:** Dynamické zvětšování a barvení tlačítek při interakci (skript `ButtonHover`).

---

## 📦 Ke stažení (Buildy)

* **[Windows (.zip)](./RoninsCurse_Windows.zip)**

---

## 📜 Licence
Projekt je šířen pod licencí MIT. Více informací v souboru [LICENSE.txt](./LICENSE.txt).

---

## 👥 Autoři
**Bob Čermák & Vít Dobrovský**