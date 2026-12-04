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
| $n_o$ | Number of output pins | – |
| $D_o$ | Output pin circle diameter | mm |
| $d_c$ | Centre hole (bearing bore) diameter | mm |
| $r_{min}$ | Smallest distance from the disc centre to the profile | mm |
| $\lambda$ | Eccentricity ratio, $EN/R$ | – |
| $T_{in}$ | Input torque | N·mm |
| $T_{out}$ | Output torque | N·mm |
| $n_d$ | Number of discs sharing the torque | – |
| $T_d$ | Torque on one disc | N·mm |
| $\theta$ | A pin's angle from the eccentric's direction | rad |
| $l$ | Lever arm of a pin force about the disc centre | mm |
| $F_i$ | Force on pin $i$ | N |
| $\kappa$ | Signed curvature of the pin-centre path ($+$ = bends towards the disc centre) | 1/mm |
| $\kappa_d$ | Signed curvature of the disc profile ($+$ = convex) | 1/mm |
| $r_p$ | Housing pin radius, $d/2$ (no clearance) | mm |
| $R_{eq}$ | Equivalent radius of a contact | mm |
| $E^*$ | Effective modulus (not the eccentricity $E$) | MPa |
| $E_1, \nu_1$ | Young's modulus, Poisson's ratio of the pin | MPa, – |
| $E_2, \nu_2$ | Young's modulus, Poisson's ratio of the disc | MPa, – |
| $\sigma_y$ | Yield strength | MPa |
| $\sigma_{allow}$ | Allowable contact stress | MPa |
| $\sigma_{max}$ | Peak contact stress | MPa |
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

### Torque on one disc
$$
T_{out} = i\,T_{in}, \qquad T_d = \frac{T_{out}}{n_d}
$$
The disc carries the output torque. Friction losses are ignored, so the torque, and with it the stress, comes out slightly high, which is the safe side. With two discs mounted $180°$ apart, each carries half, assuming they share it equally. Torque is entered in N·m and multiplied by 1000 to work in N·mm.

### Pin lever arms
$$
l(\theta) = E(N-1)\,\frac{\sin\theta}{\sqrt{1 + \lambda^2 - 2\lambda\cos\theta}}
$$
Every contact force passes through the pitch point, which is $E(N-1)$ from the disc centre, so its lever arm about the disc centre is at most $E(N-1)$, not $R$. $l$ is the perpendicular distance from the disc centre to the line from the pin centre through the pitch point; it reaches $E(N-1)$ where $\cos\theta = \lambda$. Pins with $0 < \theta < \pi$ have $l > 0$ and push; the others would have to pull, which a contact can't do, so they carry nothing. (Source: Blanche & Yang, cycloid drive force analysis.)

### Pin forces
$$
F_i = \frac{T_d\,l_i}{\sum_j l_j^2}
$$
Under load the disc turns by a tiny angle, squashing each contact by an amount proportional to its lever arm, so (treating the contacts as equal springs) each pin's force is proportional to its arm. The moments $\sum_i F_i l_i$ must add up to $T_d$, which fixes the constant. The pattern repeats every pin pitch $2\pi/N$, so the drive is turned through one pitch in small steps and every position is checked.

$$
F_{max} \approx \frac{4\,T_d}{E\,N\,(N-1)}
$$
With many pins, $\sum_j l_j^2 \to \tfrac{N}{4}\big(E(N-1)\big)^2$, which gives this closed form for the most heavily loaded pin. It is within about 5% of the pin-by-pin sum for 15 or more pins, but with few pins and a high $\lambda$ the sum drops at some positions and the true peak is up to 30% higher, so the pins are added up one by one instead. Using $R$ as the arm (the earlier $4T/(NR)$) underestimates the force by a factor of $R / \big(E(N-1)\big)$, about 2 to 2.8 for these drives.

### Where a pin touches the disc
$$
t = \frac{\theta}{N-1}
$$
The disc turns $N-1$ times slower than the eccentric, so, seen from the disc, a pin $\theta$ round from the eccentric sits at parameter $t = \theta/(N-1)$ on the pin-centre path. Check: both give the pin centre $\sqrt{R^2 + E^2 - 2RE\cos\theta}$ from the disc centre.

### Equivalent radius
$$
\kappa = -\frac{X'Y'' - Y'X''}{\left(X'^2 + Y'^2\right)^{3/2}}, \qquad
\kappa_d = \frac{\kappa}{1 - R_r\,\kappa}, \qquad
\frac{1}{R_{eq}} = \frac{1}{r_p} + \kappa_d
$$
$\kappa$ is the signed curvature of the pin-centre path (the $X$, $Y$ of section 6) at $t$: positive where it bends towards the disc centre. The disc profile is that path moved inwards by $R_r$, which makes convex bends tighter and concave ones wider, giving $\kappa_d$. Adding $\kappa_d$ covers both signs of $\frac{1}{R_{eq}} = \frac{1}{r_p} \pm \frac{1}{\rho}$: a convex disc ($\kappa_d > 0$) makes the contact sharper, and a concave valley ($\kappa_d < 0$) wraps round the pin and makes it flatter. The pin's real radius $r_p = d/2$ is used, not $R_r$: the clearance is a gap, not material, and the smaller radius gives the slightly higher stress.

### Worst contact
$$
b \propto \frac{F_i}{R_{eq,i}}
$$
The thickness a contact needs grows with its force and falls with its equivalent radius, so the worst contact is the one with the largest $F_i / R_{eq,i}$ over every loaded pin and every position. It is not the most heavily loaded pin: a little further round (about $80°$ against $59°$ on the 14:1 build), the disc is more convex and $R_{eq}$ is smaller (about $0.45$ to $0.85\,r_p$ on the designs checked). Sizing from the most heavily loaded pin alone leaves the disc 5 to 44% too thin on the designs checked. The earlier shortcut $R_{eq} \approx 1.5\,R_r$ is far too large, and because $\sigma_{max} \propto 1/\sqrt{R_{eq}}$, it underestimates the stress.

### Effective modulus
$$
\frac{1}{E^*} = \frac{1-\nu_1^2}{E_1} + \frac{1-\nu_2^2}{E_2}
$$
Both surfaces deform under load. This combines the stiffness of the pin and the disc into one value for the Hertz equation.

### Allowable contact stress
$$
\sigma_{allow} = 1.67\,\sigma_y
$$
In line contact, the maximum shear stress is below the surface: $\tau_{max} \approx 0.30\,p_{max}$. Tresca yield occurs when $\tau_{max} = \sigma_y / 2$, giving $p_{max} \approx 1.67\,\sigma_y$ at first yield. Using $\sigma_y$ directly would be the wrong comparison (tension vs contact) and would oversize the disc by about $1.67^2 \approx 2.8$ times. Designing to first yield avoids permanent dents that cause backlash. Using von Mises instead of Tresca gives $1.79\,\sigma_y$; $1.67\,\sigma_y$ is the more conservative of the two. This is a static first-yield limit, not a fatigue (pitting) limit. (Source: K. L. Johnson, *Contact Mechanics*, 1985, ch. 4.)

$$
\sigma_{allow} = \min\left(\sigma_{allow,\,disc},\ \sigma_{allow,\,pin}\right)
$$
Both surfaces carry the same peak pressure, so the weaker material sets the limit (normally the plastic disc against steel pins).

### Design stress
$$
\sigma_{design} = \frac{\sigma_{allow}}{FOS}
$$
The safety factor is applied to the stress, not built into the material values, so it can be changed without editing any materials. Because $\sigma_{max} \propto \sqrt{F}$, a factor on the stress is a factor of $FOS^2$ on the load: the disc carries $FOS^2$ times the torque before it first yields, and $b$ grows with $FOS^2$. That is the more cautious of the two choices (a factor on the load would only make $b$ grow with $FOS$), which suits printed plastics whose strength is uncertain, and it is how gear standards apply the contact (pitting) safety factor. (Source: AGMA 2001; Shigley, *Mechanical Engineering Design*, ch. 14.)

### Peak contact stress
$$
\sigma_{max} = \sqrt{\frac{F_i\,E^*}{\pi\, b\, R_{eq,i}}}
$$
Hertz line contact pressure, using $F_i$ and $R_{eq,i}$ at the worst contact. Assumes elastic, isotropic materials and no friction.

### Minimum thickness
$$
b_{min} = \frac{F_i\,E^*}{\pi\,R_{eq,i}\,\sigma_{design}^{2}}
$$
Set $\sigma_{max} = \sigma_{design}$ and solve for $b$: the thinnest disc whose contact stress stays within the design limit.

### Safety factor of a chosen thickness
$$
FOS_b = \frac{\sigma_{allow}}{\sigma_{max}(b)}
$$
For a thickness the user picks: how far its peak contact stress is below the allowable. It equals the target $FOS$ exactly at $b = b_{min}$, and below 1 the disc starts to yield (dent).

---

## 5. Output holes

### Hole positions
$$
x_k = \frac{D_o}{2}\cos\!\left(\frac{2\pi k}{n_o}\right), \quad
y_k = \frac{D_o}{2}\sin\!\left(\frac{2\pi k}{n_o}\right), \quad k = 0, 1, \dots, n_o - 1
$$
The output pins are equally spaced round a circle centred on the disc centre, so the holes are too. The first hole sits on the $+x$ axis.

### Fit conditions
Let $r_h = d_{hole}/2$ and $r_o = D_o/2$.

$$
r_o + r_h < r_{min}
$$
The holes must not break through the edge of the disc. $r_{min}$ is the bottom of the lobes, the narrowest part of the disc, found from the profile points.

$$
r_o - r_h > \frac{d_c}{2}
$$
The holes must not break into the centre (bearing) hole.

$$
2\,r_o \sin\!\left(\frac{\pi}{n_o}\right) > 2\,r_h
$$
Neighbouring hole centres are $2r_o\sin(\pi/n_o)$ apart, so that must be more than one hole diameter or the holes overlap.

These are touching limits with no minimum wall thickness. A printable disc needs some material left between features.

---

## 6. Design limits (keeping the disc smooth and buildable)

Every input that can break the disc is limited to a range worked out from the inputs before it. A value outside its range is moved to the nearest allowed value before the disc is calculated.

### Eccentricity ratio
$$
\lambda = \frac{E\,N}{R}, \qquad 0.5 \le \lambda \le 0.85, \qquad E = \frac{\lambda R}{N}
$$
Eccentricity is set as the ratio $\lambda$ (the same quantity as $K_1$ in section 3), not in millimetres, so one setting gives the same lobe shape on any size of disc. At $\lambda \ge 1$ the pin-centre path loops over itself; at or below $0.85$ the lobes stay rounded; below $0.5$ they are too shallow to carry much load.

### No undercut
$$
\rho_{min}(R, N, E) - R_r \ge r_{tip}, \qquad r_{tip} = 0.5 \text{ mm}
$$
Moving a curve inwards by $R_r$ makes its bends tighter by $R_r$. Where the pin-centre path bends more tightly than $R_r$, the moved curve folds over itself and the lobe tip becomes a sharp point (undercut). $\rho_{min}$ is the path's smallest radius of curvature, on the parts that bend towards the disc centre:

$$
\rho = \frac{\left(X'^2 + Y'^2\right)^{3/2}}{\left| X'Y'' - Y'X'' \right|}, \qquad
X = R\cos t - E\cos(Nt), \quad Y = -R\sin t + E\sin(Nt)
$$

There is no closed form for the largest $\lambda$ that meets this, so it is found by **bisection**: $\rho_{min}$ falls as $\lambda$ grows, so halve the interval between a passing and a failing $\lambda$ until it is small enough. The upper limit on $\lambda$ is the lower of this and $0.85$.

### Pin spacing
$$
d \le 2R\sin\!\left(\frac{\pi}{N}\right) - 2c - g, \qquad g = 0.2 \text{ mm}
$$
Neighbouring pin centres are $2R\sin(\pi/N)$ apart; each pin and its clearance must fit in that with a gap $g$ to spare. This is the stricter, practical form of $R_r < R\sin(\pi/N)$ in section 3.

### Hole walls
Let $w = 2$ mm be the least material allowed between any two holes, or between a hole and the edge, with $r_c = d_c/2$, $r_h = d_{hole}/2$ and $r_o = D_o/2$ as in section 5.

$$
r_o - r_h \ge r_c + w, \qquad r_o + r_h \le r_{min} - w, \qquad 2r_o\sin\!\left(\frac{\pi}{n_o}\right) - 2r_h \ge w
$$
These are the section 5 fit conditions with a wall added, so holes can never touch or nearly touch. They give the limits for each hole control:

$$
d_c \le 2\left(r_{min} - 2w - 2r_{h,min}\right)
$$
The centre hole must leave room for a ring of the smallest output holes ($d_p = 1$ mm) with a wall on each side.

$$
r_h \le \min\!\left( \frac{r_{min} - r_c - 2w}{2},\ \frac{2s\,(r_{min} - w) - w}{2 + 2s} \right), \qquad s = \sin\!\left(\frac{\pi}{n_o}\right)
$$
The largest hole that fits between the centre hole and the edge (first term) and beside its neighbours when pushed out as far as the edge allows (second term). The largest output pin is then $d_p = 2r_h - 2E - c$. The output pin count is limited to the largest $n_o$ for which the smallest hole still fits beside its neighbours.

$$
\max\!\left(r_c + r_h + w,\ \frac{2r_h + w}{2s}\right) \le r_o \le r_{min} - r_h - w
$$
The output pin circle sits between the centre hole and the edge, far enough out for neighbouring holes to clear each other.

### Order the limits are applied in
Housing pin diameter, then $\lambda$ (so $E$), then the profile (so $r_{min}$), then centre hole, output pin count, output pin diameter and output pin circle. Each limit uses only values already settled, so they can't conflict. Where two controls compete for the same space, the one earlier in this order keeps its value: a large centre hole shrinks the output pins, not the other way round.