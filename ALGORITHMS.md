# Algorithms & Formulas

Every formula the Cycloidal Drive Generator uses, where it came from, and where it lives in the code.

**Status key:** Planned / In progress / Done (implemented and tested)

**Units:** lengths in **mm**, forces in **N**, stresses and moduli in **MPa** (= N/mm²), torque in **N·mm**, angles in **radians**.

---

## 1. Input parameters

| Symbol | Name | Unit | Notes |
|---|---|---|---|
| $D$ | Housing pin circle diameter | mm | |
| $d$ | Housing pin (roller) diameter | mm | |
| $c$ | Pin clearance | mm | Added to the pin radius in the profile (my build uses 0.1) |
| $N$ | Number of housing pins | – | |
| $E$ | Eccentricity | mm | Input cam offset. **Not** the same as $E^*$ (modulus) |
| $b$ | Disc thickness | mm | Simple mode: user input. Optimal mode: calculated (§6) |
| $N_p$ | Number of output pins | – | |
| $d_p$ | Output pin diameter | mm | |
| $D_p$ | Output pin circle diameter | mm | |
| $T_{out}$ | Output torque | N·mm | Optimal mode only |
| $E_1, \nu_1$ / $E_2, \nu_2$ | Young's modulus / Poisson's ratio of pin / disc | MPa / – | Optimal mode only |
| $\sigma_{allow}$ | Allowable contact stress | MPa | Optimal mode only |

> Earlier drafts called the thickness *z*. It's now **$b$**, to match the Hertz contact formula where it's the contact length.

## 2. Derived values

| Formula | Meaning | Status | Code |
|---|---|---|---|
| $R = D/2$ | Pin circle radius | Planned | |
| $R_r = d/2 + c$ | Pin radius used in the profile (pin radius + clearance) | Planned | |
| $\text{Lobes} = N - 1$ | Number of lobes on the disc | Planned | |
| $i = (N-1):1$ | Reduction ratio; output turns the **opposite** way to the input | Planned | |
| $d_{hole} = d_p + 2E + c$ | Output hole diameter in the disc (pin + wobble on each side + clearance) | Planned | |

## 3. Disc profile

For $0 \le t \le 2\pi$:

$$
X(t) = R\cos(t) - R_r\cos(t + \psi) - E\cos(Nt)
$$

$$
Y(t) = -R\sin(t) + R_r\sin(t + \psi) + E\sin(Nt)
$$

with the helper function

$$
\psi(t) = \arctan\!\left( \frac{\sin\big((1-N)t\big)}{\dfrac{R}{EN} - \cos\big((1-N)t\big)} \right)
$$

- **Status:** Planned
- **Code:** 
- **Source:** standard parametric cycloid-disc form (O. Younis, *"Building a cycloidal drive with SOLIDWORKS"*); already used in SolidWorks for the 14:1 hardware build
- **Implementation notes:**
  - Write $\frac{R}{EN}$ as `R / (E * N)`. `R / E * N` means $(R/E) \times N$.
  - If $EN < R$ (§4), the denominator is always positive, so `Math.Atan` is safe. `Math.Atan2(numerator, denominator)` gives the same result and is safe whatever happens.
  - Sign conventions differ between sources, so verify by plotting.

### Test cases
| Case | R | R_r | N | E | t | Expected X | Expected Y |
|---|---|---|---|---|---|---|---|
| Course example | 50 | 5 | 10 | 2 | 0 | _hand-calc_ | _hand-calc_ |
| Course example | 50 | 5 | 10 | 2 | π/4 | _hand-calc_ | _hand-calc_ |
| My 14:1 build | 29 | 2.6 | 15 | 1 | 0 | _hand-calc_ | _hand-calc_ |
| My 14:1 build | 29 | 2.6 | 15 | 1 | π/4 | _hand-calc_ | _hand-calc_ |

The 14:1 build is a real design already proven in SolidWorks, which makes it a good **regression test**.

## 4. Validation constraints

| Rule | Formula | Why | Status |
|---|---|---|---|
| Smooth profile | $E \cdot N < R$ | Keeps $\frac{R}{EN} > 1$, so the ψ denominator never reaches zero and there are no cusps | Planned |
| Recommended range | $0.5 \le \frac{EN}{R} \le 0.8$ | Healthy range used in the 14:1 build (warning, not error) | Planned |
| Pins don't overlap | $R_r < R\sin\!\left(\frac{\pi}{N}\right)$ | Neighbouring pin centres are $2R\sin(\pi/N)$ apart | Planned |
| Undercut | _to research_ | $R_r$ too large compared with the profile's curvature makes the profile loop | Planned |
| Output holes fit in the disc | _to research_ | Holes mustn't break into the lobe roots or the centre bearing seat | Planned |
| Two-disc hole pattern | _to research_ | For two identical discs 180° apart, the output pin count must suit the lobe count (e.g. 14 lobes → 8 pins works, 6 doesn't) | Planned |

## 5. Disc thickness: Simple mode

$b$ = user input (`double`, mm). No calculation.

- **Status:** Planned

## 6. Disc thickness: Optimal mode (Hertzian contact stress)

Each pin/lobe contact is treated as **two cylinders in line contact**, with contact length = disc thickness $b$.

| Step | Formula | Assumptions | Status |
|---|---|---|---|
| Max pin force | $F_{max} \approx \dfrac{4\,T_{out}}{N R}$ | Simplified load sharing; source to confirm (Blanche & Yang) | Planned |
| Effective modulus | $\dfrac{1}{E^*} = \dfrac{1-\nu_1^2}{E_1} + \dfrac{1-\nu_2^2}{E_2}$ | Linear elastic, isotropic materials | Planned |
| Equivalent radius | $R_{eq} \approx 1.5\,R_r$ | Simplification. Exactly, $\frac{1}{R_{eq}} = \frac{1}{R_r} \pm \frac{1}{\rho}$ with $\rho$ = local lobe curvature | Planned |
| Peak contact stress | $\sigma_{max} = \sqrt{\dfrac{F_{max}\,E^*}{\pi\, b\, R_{eq}}}$ | Hertz line contact, no friction | Planned |
| **Minimum thickness** | $b = \dfrac{F_{max}\,E^*}{\pi\,R_{eq}\,\sigma_{allow}^{2}}$ | Set $\sigma_{max} = \sigma_{allow}$ and solve | Planned |

**Implementation notes:**
- The denominator is all of $\pi R_{eq} \sigma^2$: `F * eStar / (Math.PI * rEq * sigma * sigma)`
- `^` in C# is XOR, **not** a power. Use `sigma * sigma` or `Math.Pow(sigma, 2)`.
- Name the eccentricity and the effective modulus differently in code, for example `eccentricity` and `effectiveModulus`.

**Open questions:**
- $\sigma_{allow}$ should be an allowable **contact** stress, not tensile yield. Find values for each material.
- Where does the safety factor go: on $T_{out}$, or on $\sigma_{allow}$?

**Deliberately left out (for now):**
- **Friction.** Hertz assumes frictionless contact, and friction barely changes the peak contact pressure, so it doesn't affect the thickness calculation. It matters for **efficiency, heat and wear** (especially with plain pins and no rollers, as on the 14:1 build), so it could be a later "efficiency estimate" feature. Note: friction belongs to a **material pair + lubrication**, not to a single material, so it shouldn't go on the `Material` record.
- **Speed.** Hertz is a *static* calculation, so speed doesn't change the thickness. Speed matters for **heat** (plastic sliding contacts are limited by **PV = contact pressure × sliding velocity**), **fatigue** (more revolutions = more load cycles) and dynamic loads. Possible later feature: an input speed (rpm) → a PV check as a **warning** for plastic parts.
- **Housing.** It isn't part of the contact calculation. It comes later.

### Material data

**Allowable contact stress method (proposed):** in Hertz line contact, the material first yields *below* the surface when
$$
p_{max} \approx 1.67\,\sigma_y
$$
(Johnson, *Contact Mechanics*; Tresca criterion). So $\sigma_{allow} = 1.67\,\sigma_y$, and the **safety factor is applied separately** in the calculation, not built into the library values.

**Which material's σ_allow to use:** the **weaker** of the two contacting parts, which is the plastic disc against steel pins.

| Id | Material | E (MPa) | ν | σ_y (MPa) | σ_allow (MPa) | Density (g/cm³) | Basis |
|---|---|---|---|---|---|---|---|
| pla | PLA | 3000 | 0.35 | ~50 | 83 | 1.24 | Typical FDM values; 1.67 σ_y |
| petg | PETG | 2100 | 0.37 | ~45 | 75 | 1.27 | Typical FDM values; 1.67 σ_y |
| abs | ABS | 2200 | 0.35 | ~40 | 67 | 1.04 | Typical FDM values; 1.67 σ_y |
| ss304 | 304 stainless (annealed) | 193000 | 0.29 | 215 | 359 | 8.00 | Standard handbook values; 1.67 σ_y |

> **Note:** Plastic values are typical datasheet figures. **FDM-printed parts are usually weaker** (layer adhesion, infill), so treat them as approximate and keep a healthy safety factor. All four materials now use the same 1.67 σ_y basis.

---

## Change log
| Date | Change |
|---|---|
| 2026-12-02 | File created |
| 2026-12-02 | Added formulas from "Formulas Used" notes: ψ helper (bracket/variable fixes), EN < R, pin interference, Hertz thickness chain (F_max, E*, R_eq, b). Added clearance, output hole formula, EN/R range and two-disc hole-pattern rule from the 14:1 hardware build. Renamed thickness z → b. |
| 2026-12-02 | Deferred friction and speed (with reasons). Added material data: ABS and 304 stainless (σ_allow = 1.67 σ_y method), documented the user's PLA/PETG entries. |
| 2026-12-02 | PLA (30 → 83 MPa) and PETG (28 → 75 MPa) switched to the 1.67 σ_y basis so all materials are consistent. |
