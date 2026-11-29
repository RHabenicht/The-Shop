# Rigger 3 Revised coverage

Rigger 3 Revised supplies the rules and prices. Rigger 2 source records are conversion inputs only.

| Area | Implemented behavior | Printed reference |
| --- | --- | --- |
| Published vehicles | 192 named vehicle/drone variants; searchable reference sheets and HTML export; printed fields and factory features retained | 158–193 |
| Named equipment | 71 weapons, ammunition, missiles, naval ordnance, deck accessories, autosofts and accessory variants; printed units and source references | 90–101 |
| Workspaces | 13 allocations; occupant size, vehicle Body cubed and actual miscellaneous object mass; separate equipment costs | 62, 119–120 |
| Components | 117 chassis and 379 power plant combinations; original units retained | 194–205 |
| Functional upgrades | Speed, acceleration, Handling, cargo, Load, depth, Economy, fuel storage and Signature; chassis and plant limits | 114–116 |
| Underwater vehicles | Sealed non-submarine starting depth, drone multiplier, depth maximum and reinforcement weight | 115 |
| Hull installations | General Hull Factor substitution; Hull load upgrades, Bulwark, naval stations and mount budgets | 114–116, 132, 138 |
| Design enhancements | Auxiliary and hybrid engines, fin drives, smart materials, special storage, setup, flight and water profiles | 116–119 |
| Facilities and robots | Amenities, People Space, work spaces, robot Pilot, reflexes, neural networks and Adaptation Pool options | 119–121 |
| Engine and controls | Design/customization costs and limits; drive-by-wire allocation; suspension, Autonav and remote control | 125–130 |
| Protection | Vehicle, personal ballistic, concealed, ablative and smart armor; seals, life support, roll bars | 131–134 |
| Signature systems | Active thermal masking and venting, baffles, radar materials, noisemakers | 134–135 |
| Weapons | Mount budgets, turret Weapon Values, arcs, pop-up/anti-aircraft combinations, recoil, aircraft door guns | 135–142 |
| Naval equipment | Launch stations, tubes/loaders, storage racks and external/internal ordnance mounts; two Kingfishers per heavy slot or tube | 91, 137–141 |
| Payload | Actual item count, weight, list price and cargo; weapons/ordnance assigned to numbered mounts | 135–141 |
| Turret storage | Per-turret CF and seating; stored cargo does not consume vehicle CF twice | 140 |
| Electronics | Sensors, sonar, ECM/ECCM/ED/ECD, ports, amplifiers, encryption and relay units | 142–148 |
| Accessories | Drop tanks, amphibious packages, security, crane/winch, drone racks, arms, clinics, seating, tires | 149–155 |
| Retrofit quotes | 165 catalog entries; printed parts prices, Availability, SI and customization capacity; source and installation references | 122–155 |
| Individual equipment | Different arm strengths, mount-specific recoil and amplifiers; design and retrofit pricing | 137, 147, 152 |
| Factory equipment | Printed included arms, seals, tubes, launch controls, amenities, decks and GridLink; no duplicate charges | 202–205 |
| Old saves | All 128 standard source names are classified for revised conversion, removal or missing replacement specifications; original evidence retained | Conversion uses the revised entries above |
| Sheet export | Ratings, price, operating modes, payload, mounting, retrofit totals, references, import report and GM review | 113, 121 |

## Source limits and player data

The book requires final GM approval. Signature limits, secret engine reliability tests, unusual designs and campaign adjustments are recorded for that review. They do not prevent preparing a proposed vehicle sheet. Permanent engine Stress can be recorded after the GM resolves the secret test.

A dash in a parts Street Index table remains unpriced on the street until a GM override is supplied. The printed list cost and physical equipment effects remain available. Unknown street prices are never zeroed.

Some engine tables and the fuel-enlargement table use incompatible units. Additional storage is retained in the enlargement table's units beside the original tank capacity. The program does not invent a liters/bars/PF conversion.

The p. 195 Cars: All Others battery formula is retained for all remaining car chassis. A nonpositive starting Acceleration receives a source note; functional upgrades or another engine are needed before movement. No unprinted minimum rating is substituted.

Named equipment from pp. 90–101 supplies its printed price and weight automatically; missing weights remain identified as unlisted. Other weapons, ammunition, passengers, tools and electronic devices need actual payload inputs. Selecting a generic vehicle component does not identify a particular model. Published vehicle sheets retain the book's complete ratings and are not editable chassis reconstructions. Physical mount/space costs already reserved by a catalog entry must not be entered a second time as payload cargo.

The old medical-treatment record contains patient count but no revised clinic rating. The old drone-rack record contains storage space but no carried drone Body. Such incomplete records retain their original data and a conversion explanation. Revised components can be selected in the catalog once those actual specifications are known. Obsolete aggregate engine-budget checks and old price modifiers are discarded. Convertible tops retain their current revised p. 150 implementation. Homebrew or unknown options are removed from the active design. Arms, recoil, amplifiers and tires use the same current calculators as new designs; no copied pricing formula is retained in the importer. Source history never supplies executable rules or prices.

## Verification before packaging

Windows CI publishes the self-contained application and runs the full desktop regression executable. The rules audit independently checks the electronics tables at every rating and turret specifications across all supported variants, plus targeted arithmetic, prerequisites, factory equipment and mixed manufacture/retrofit tests. Every stock combination is calculated and round-tripped through JSON. Catalog quote sweeps check execution and consistency, not numerical correctness of every combination. Desktop tests include invalid grid edits, missing quote prerequisites, file overwrite/reopen, conversion and HTML output.

The Windows workflow builds the installer after the source checks, tests installation, shortcut creation, installed startup, repair, saved-file preservation and uninstall, then uploads the tested package with its report and checksum. Run the rules audit locally with `dotnet run --project tests/TheShop.Rules.Audit -c Release`; Windows CI also runs it before the desktop checks.
