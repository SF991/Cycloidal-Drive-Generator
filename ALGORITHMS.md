# Algorithms & Formulas

The formulas the Cycloidal Drive Generator uses, and why each one is used.

**Units:** lengths in mm, forces in N, stresses and moduli in MPa (= N/mm²), torque in N·mm, angles in radians.

---

## Symbols

| Symbol | Meaning | Unit |
|---|---|---|
| $D$ | Housing pin circle diameter | mm |
| $d$ | Housing pin diameter | mm |
| $c$ | Pin clearance | mm |
| $N$ | Number of housing pins | – |
| $E$ | Eccentricity (not the same as $E^*$) | mm |
| $t$ | Curve parameter, $0 \le t \le 2\pi$ | rad |
| $b$ | Disc thickness (Hertz contact length) | mm |
| $d_p$ | Output pin diameter | mm |
| $T_{out}$ | Output torque | N·mm |
| $E_1, \nu_1$ | Young's modulus, Poisson's ratio of the pin | MPa, – |
| $E_2, \nu_2$ | Young's modulus, Poisson's ratio of the disc | MPa, – |
| $\sigma_y$ | Yield strength | MPa |
| $FOS$ | Factor of safety | – |

---

## 1. Derived geometry

$$
R = \frac{D}{2}
$$
The profile equations work in radii.

$$
R_r = \frac{d}{2} + c
$$
The pin radius plus clearance, so the disc profile comes out with running clearance already built in (no separate offset step needed).

$$
\text{Lobes} = N - 1
$$
The disc needs one fewer lobe than there are pins so it creeps back by one lobe per input revolution.

$$
i = \frac{N-1}{1}
$$
Reduction ratio. One input revolution moves the disc by one lobe, so it takes $N-1$ input revolutions for one output revolution. The output turns the opposite way to the input.

$$
d_{hole} = d_p + 2E + c
$$
The disc wobbles by $E$ in every direction, so each output hole must be larger than its pin by $E$ on each side, plus clearance.

---

## 2. Disc profile

$$
X(t) = R\cos(t) - R_r\cos(t + \psi) - E\cos(Nt)
$$

$$
Y(t) = -R\sin(t) + R_r\sin(t + \psi) + E\sin(Nt)
$$

$$
\psi(t) = \arctan\!\left( \frac{\sin\big((1-N)t\big)}{\dfrac{R}{EN} - \cos\big((1-N)t\big)} \right)
$$

**Why:**
- $R\cos t,\ R\sin t$ trace the pin circle.
- $E\cos(Nt),\ E\sin(Nt)$ add the eccentric wobble, which goes round $N$ times per revolution and creates the lobes.
- $R_r\cos(t+\psi),\ R_r\sin(t+\psi)$ offset the curve inwards by the pin radius along its normal, so the disc touches the pins rather than passing through their centres. $\psi$ is the angle of that normal.

**Source:** standard parametric cycloidal disc form (O. Younis, *Building a cycloidal drive with SOLIDWORKS*). Already used in SolidWorks for the 14:1 hardware build.

---

## 3. Geometry conditions

$$
E \cdot N < R
$$
Keeps $\frac{R}{EN} > 1$, so the denominator of $\psi$ is always positive. That prevents cusps and loops in the profile, and means plain $\arctan$ never jumps.

$$
0.5 \le \frac{EN}{R} \le 0.8
$$
Recommended range (used on the 14:1 build): smooth, well-rounded lobes without being too shallow.

$$
R_r < R\sin\!\left(\frac{\pi}{N}\right)
$$
Neighbouring pin centres are $2R\sin(\pi/N)$ apart, so each pin's radius must be less than half of that or the pins overlap.

---

## 4. Disc thickness: Hertzian contact stress

Each pin and lobe contact is treated as two cylinders in line contact, with the contact length equal to the disc thickness $b$. Contact stress is what limits the disc, so it sets the minimum thickness.

### Maximum pin force
$$
F_{max} \approx \frac{4\,T_{out}}{N R}
$$
Torque is shared unevenly between several pins at once. This approximation gives the load on the most heavily loaded pin. (Source to confirm: Blanche & Yang, cycloid drive force analysis.)

### Effective modulus
$$
\frac{1}{E^*} = \frac{1-\nu_1^2}{E_1} + \frac{1-\nu_2^2}{E_2}
$$
Both surfaces deform under load. This combines the stiffness of the pin and the disc into one value for the Hertz equation.

### Equivalent radius
$$
R_{eq} \approx 1.5\,R_r
$$
The exact value is $\frac{1}{R_{eq}} = \frac{1}{R_r} \pm \frac{1}{\rho}$, where $\rho$ is the lobe's local radius of curvature at the contact. $1.5R_r$ is a simplification that avoids calculating $\rho$ at every contact point.

### Allowable contact stress
$$
\sigma_{allow} = 1.67\,\sigma_y
$$
In line contact, the maximum shear stress is below the surface: $\tau_{max} \approx 0.30\,p_{max}$. Tresca yield occurs when $\tau_{max} = \sigma_y / 2$, giving $p_{max} \approx 1.67\,\sigma_y$ at first yield. Using $\sigma_y$ directly would be the wrong comparison (tension vs contact) and would oversize the disc by about $1.67^2 \approx 2.8$ times. Designing to first yield avoids permanent dents that cause backlash. (Source: K. L. Johnson, *Contact Mechanics*, 1985, ch. 4.)

### Design stress
$$
\sigma_{design} = \frac{\sigma_{allow}}{FOS}
$$
The safety factor is applied here, not built into the material values, so it can be changed without editing any materials. Use the weaker of the two contacting materials (the plastic disc against steel pins).

### Peak contact stress
$$
\sigma_{max} = \sqrt{\frac{F_{max}\,E^*}{\pi\, b\, R_{eq}}}
$$
Hertz line contact pressure. Assumes elastic, isotropic materials and no friction.

### Minimum thickness
$$
b = \frac{F_{max}\,E^*}{\pi\,R_{eq}\,\sigma_{design}^{2}}
$$
Set $\sigma_{max} = \sigma_{design}$ and solve for $b$: the thinnest disc whose contact stress stays within the design limit.
