# The Shop 2.0

The Shop 2.0 is a vehicle and drone builder for *Shadowrun Third Edition*. As you change a design, you can check its cost and carrying capacity under the rules in *Rigger 3 Revised*. When you’re ready, print a vehicle sheet for your gamemaster (GM).

NightLife updated the program with permission from James Ojaste, who wrote the original *Rigger 2* version of The Shop. Spoon tested the update.

## Install on Windows

Download **The Shop 2.0, version 2.0.0**, for 64-bit Windows 10 or 11 from [GitHub][installer] or [SourceForge][mirror]. Run `The-Shop-2.0-Setup-x64.exe`. If you prefer the [GitHub ZIP package][zip], extract it first. It includes the same installer along with instructions, the Windows test report and a SHA-256 checksum.

Setup includes the .NET desktop runtime and installs The Shop 2.0 for your Windows account without administrator rights. Open the program from the Start menu. The workshop image and credits appear for six seconds before the editor opens. You can use it offline.

To update an existing installation, run Setup again. It remembers the previous folder. See the [installation instructions][install-notes] for help with repairs or removal.

## Build your first vehicle

Select **SUV** under **Chassis** and **Diesel** under **Power plant**. Set **Availability class** to **Standard**, leave the other fields at their defaults and choose **Calculate**. The SUV costs 105 Design Points (DP), or ¥10,500. It has room for 18 CF of cargo and can carry up to 1,000 kg. Cargo Factor (CF) measures space. Load measures weight.

Suppose you need another 1 CF. Open **Design upgrades…** and enter `5` beside **Cargo +0.2 CF (1 DP)**. Choose **Apply**, then **Calculate**. The SUV now has 19 CF and costs ¥11,000. It can still carry 1,000 kg.

Use **Catalog mods…** for fittings built into the vehicle and **Payload / equipment…** for what it carries. If you’re adding parts to a finished design, use **Retrofit quote…**. The sheet prices those parts separately.

Enter a **Vehicle name** and choose **Save design…**. Keep the JSON file so you can return to it with **Open design…**. For the GM’s copy, choose **Export HTML…** and open the sheet in a browser. Print it or choose **Save as PDF** in the print dialog.

If the book lists a dash for an item’s Street Index, you can hand the sheet to the GM with the street price pending. For a customized engine, leave **Permanent engine Stress** blank until the GM resolves the secret reliability test.

### Look up a vehicle from the book

Open **Vehicle catalog…** to search the 192 published vehicle and drone variants on pp. 158–193. Choose **Export vehicle sheet…** to print a copy from your browser. These sheets keep the book’s paired ratings, parentheses, People Space, units, list prices and dashes. They’re read-only. To build a version you can change, start with a chassis in the main editor.

### Open a vehicle from the original Shop

Choose **Import .shp…** and select a file from the original Shop. The importer accepts the `Shop v1.40` header. Check the proposed chassis and power plant before choosing **Start new design**. If the names don’t identify a single combination, the importer uses your current selections. In that case, you can cancel, change the selections and reopen the file.

Save the converted design as JSON. **Legacy reference…** keeps the original entries and markups with it. The conversion notes also appear on the printed sheet. *Rigger 3 Revised* supersedes *Rigger 2* throughout the active design.

<details>
<summary>What carries over from a .shp file</summary>

The importer recognizes all 128 standard option names in the original archive. It checks related choices together, regardless of their order in the save file. If a group fails a revised requirement, the notes explain what was excluded. Unrelated choices can still carry over.

The importer converts older units and options recorded as switches at level zero. It recalculates sensor increases, control allocations, seating and turret variants. Tires, amplifiers, arm enhancements and recoil settings for individual mounts use the same rules as a new design. A convertible top costs nothing at manufacture, has a retrofit price and requires a roll bar with a ring mount (p. 150).

Some old records lack a detail the revised rules require. A patient count doesn’t give the clinic’s rating, for instance, and the space reserved for a drone rack doesn’t identify the drone’s Body. Check the notes and choose the revised equipment once you know those values.

The importer discards the old combined engine budget and recalculates prices for Luxury vehicles and Medical or NonCombat specialties. Obsolete rules, homebrew options, unrecognized entries and the old Unusual and Special markups remain only in the import history.

</details>

## Design reference

There are 117 chassis, with 379 compatible combinations of chassis and power plant. Alongside road vehicles and drones you’ll find trailers, rail vehicles, boats, ships, submarines, sea sleds, hovercraft, aircraft and rocket craft. The catalog covers 226 modification rules. Page references are to *Rigger 3 Revised*. See the [coverage table][coverage] for a breakdown by topic.

<details>
<summary>Vehicle price, Street Index and Availability</summary>

The Shop multiplies total Design Points by 100 and by the chassis markup, including any **Markup adjustment**. It then adds separate nuyen charges to get the base price. Street Index applies to the vehicle. Catalog equipment uses its own index, and the sheet gives installed retrofit parts a separate total.

Choose an **Availability class** to calculate the target number and base acquisition time. Divide the base price by ¥20,000, round up and use 2 if the result is lower. Add the class modifier below. The result gives both the target number and the base time in days (p. 113).

| Vehicle class | Availability modifier | Base Street Index |
| --- | ---: | ---: |
| Standard | 0 | 1 |
| Luxury | +4 | 2 |
| Security | +6 | 2 |
| Military | +10 | 3 |

The book gives a military Street Index of 3 or higher. The editor starts at 3. Radar-absorbent materials and factory-installed smart armor require at least Military class. Ablative armor requires at least Security class.

With **Street Index override** blank, the Medical specialty adds 0.5 to the base index and NonCombat adds 1. Smart materials add 1. A fin drive already includes smart materials, so select only the fin drive. It adds 1 to Street Index and 4 to the Availability target number. Acquisition time stays the same (pp. 117–118).

A number in **Street Index override** replaces the entire calculated vehicle index, including modifiers. This also applies to numbers in older JSON saves. If the GM assigns an index for a particular item, enter it on that item. A dash in the equipment or parts table leaves the affected street total pending until then. The sheet still shows list cost and capacity.

The GM decides the final price and Availability when approving the design (pp. 113, 121).

</details>

<details>
<summary>Engines, Handling and capacity upgrades</summary>

In **Design upgrades…**, enter the number of steps you want (pp. 115–116). Each cargo step adds 0.2 CF. Each Load step adds 10 kg on most vehicles, including Hull-rated vessels, and 1 kg on Body 0 vehicles. Clear the corresponding cargo or load override before adding steps. Economy increases by 5% of the starting rating per step, up to the power plant’s maximum. The GM sets the limit on Signature improvements.

If the chassis lists on-road and off-road Handling, you can improve them separately. A power plant with two operating speeds has separate upgrades, customization costs and limits for each. Turbocharging and the Speed bonus from drive-by-wire affect both operating speeds. On fixed-wing aircraft, Speed upgrades raise flight speed and leave stall speed alone.

Hybrid engines and fin drives change the starting ratings before upgrades. Smart materials raise the maximum ratings (pp. 117–119). For a second power plant, choose **Auxiliary engine…**. The auxiliary has half its usual Speed and Acceleration. The editor uses the lower starting Load and the lower maximum Load of the two engines, then accounts for the auxiliary’s DP, space and installed weight (p. 116).

To find the engine work on p. 125, open **Catalog mods…** and search for `engine customization`. Speed, Acceleration and Load each have a price for the first level and a rate for further levels. The reliability test on the sheet depends on whether the engine was customized at manufacture or as a retrofit. Nitrous oxide injectors have their own catalog entry.

Turbocharging or superconductive drive costs 75% of the power plant’s DP per level. It raises Speed, the Speed limit and Acceleration while lowering Signature. The Economy penalty applies after the other design changes. With drive-by-wire, divide a total bonus of 10% among Speed, Acceleration and Load. The editor applies it last and rounds whole-number ratings down (pp. 126, 129).

Suspension and control surface costs depend on the chassis. Tire choice affects how much Handling improves, and off-road suspension also changes Speed and Economy. With improved suspension or drive-by-wire, the editor assumes dual-purpose tires for Handling if you haven’t picked a type. To price tires, choose one type and enter the actual count. Enter the number of tires that get the runflat upgrade separately. Spares have their own cost and storage requirement (pp. 129–130, 154–155).

A motorcycle sidecar adds cargo space. Its size determines the Handling penalty. Speed drops by 15 and Economy by 10% (pp. 154–155).

</details>

<details>
<summary>Equipment, passengers and workspaces</summary>

Open **Payload / equipment…**, then **Equipment catalog…**, to search 71 entries (pp. 90–101). Check the sale unit before entering a quantity. For ammunition sold in packs of ten, a quantity of 2 buys 20 rounds and adds the weight of two packs. Choose **Add to payload**, then **Apply**.

Each entry shows the book’s price, weight, Availability and Legality where listed. Deck accessories and autosofts use the selected rating. The save file keeps the catalog ID and rating so the editor can look up the current figures when you recalculate. Cyberware and the unpriced system-control rig emulator (SCRE) are reference entries.

For an autosoft in use, select **Installed / active**. The drone needs an interpretation system. Each active rating must be no higher than Pilot, and the sum can’t exceed twice Pilot. Activate one copy of each autosoft. For Performance Profile, enter the vehicle model.

Factory equipment already counts toward prerequisites and mount assignments. Its cost and capacity use are included in the chassis. For an added fitting, check what the catalog has already charged before entering a manual cost or payload row. A drone rack, for example, has its own weight. The assembled drone goes in the payload. Rack sizes cover Body 0–3 aerial drones. Enter actual weights for crew and other carried items.

Use **Workspaces…** to reserve space and load for a clinic, workshop or other activity. The 13 workspace types include places for patients and technicians, magical workspaces and space for vehicles or aircraft. Choose the occupant size, including **Dwarf only** or **Troll** where appropriate. Vehicle workspaces use Body to calculate space and the maximum weight for that Body on p. 62. For miscellaneous objects, enter the actual mass (pp. 119–120).

For a clinic, count the patients and medtechs under either **Workspaces…** or the corresponding People Space entries. Using both doubles the allocation. Reserve room for workshop or facility equipment separately and enter its purchase price, including tools, as a manual cost. Partial amenities serve groups of up to 50 (pp. 119–120).

Special machinery takes up the space you specify and requires a GM markup. If you’re fitting special storage, the machinery uses space while the designated storage volume remains available as cargo (pp. 118–120).

When adding seats, enter only the new seats. Standard, reinforced, folding and ejection seats are available, as are medical clinics and Valkyrie modules. The two-point armor limit per bench doesn’t apply to bucket seats (pp. 151–155).

A new mechanical arm starts with Strength equal to Body squared. Factory arms keep their printed Strength. An enhancement in **Catalog mods…** applies to every arm. To give each arm a different Strength, use the **Individual equipment** tab in **Payload / equipment…**. The editor checks the limit and charges cost and weight per arm (pp. 62, 151–152).

Enter a crane’s lifting capacity or a winch’s pulling capacity in kilograms. Body or Hull Factor limits the capacity. A crane costs its lifting capacity divided by 50 in DP. It takes up 15 CF in total and uses 80 kg of Load per point of Body or Hull Factor. Generators are available for trailers, barges and rail cars (pp. 114, 150–155).

</details>

<details>
<summary>Controls, sensors and electronics</summary>

Rigger adaptation includes a datajack port. A remote-control interface requires sensors and gives the vehicle a base Pilot of 1. Enter the final rating you want for Pilot or Autonav. Motorbikes need gyro-stabilization for remote control or Autonav 2 and above. Other options include GridLink, adjusted or secondary controls, contingency maneuver controls, advanced passenger protection and removal of the manual controls (pp. 126–131).

Robotic Pilot programming replaces drone Pilot programming. The final Pilot rating and Adaptation Pool govern the costs and limits for robotic reflexes, improved neural networks, fuzzy logic and multi-object manipulation (pp. 119–121).

For sensors or standard sonar, enter the final rating. To replace a factory system, choose a higher rating. The new system costs its full DP and uses its full space and load. There’s no credit for the old one. Standard sonar is available on ships and submarines. Towed-array sonar has a separate rating (pp. 147–148).

A magnetic-anomaly detector on a fixed-wing aircraft, rotorcraft or vectored-thrust aircraft requires a sensor system, as do over-the-horizon sensors on ships. Both use the final Sensor rating to calculate DP (p. 146). Proximity alerts also need sensors. For improved anti-theft security, enter a final rating from 3 to 10. The electric anti-theft system is a separate option (pp. 149–150).

The electronics fittings on p. 146 reserve space for the device. For displays, enter total screen size in 20 cm units. For a radio or personal tactical communications unit, enter Flux before the electronics port bonus. For other devices, enter the unit count. Add the device’s purchase price and weight under **Payload / equipment…**. Leave **Unit CF** at zero if the fitting already accounts for the space. Price the port separately.

Remote-control encryption and retransmission units use the rules on p. 147. **Retransmission power amplifier** sets the same Flux for each installed unit and rounds cargo down per amplifier. Generic power amplifiers have a separate entry. For different ratings, use **Individual equipment** and name the device each amplifier serves. This works for new designs and retrofits.

ECM and ECCM range from 1 to 10. Electronic deception and electronic counter-deception (ED and ECD) range from 1 to 6. The catalog also includes BattleTac FDDM and IVIS receivers, ship CCSS integration, dipping sonar and spotlights (pp. 142–148).

</details>

<details>
<summary>Armor, Signature and mounts</summary>

Enter the additional points you want for vehicle armor, concealed armor or Bulwark. The sheet shows the resulting protection and Handling. Crash cages and roll bars are separate fittings. Other protection options include personal ballistic armor, smart armor and chameleon paint. Ablative armor is available only as a retrofit (pp. 131–134, 153).

The sheet shows separate radar and infrared Signatures for radar-absorbent materials and thermal baffles. Active thermal masking uses 3 CF and 100 kg. Its level can’t exceed the total levels of engine customization, and the editor prices it as a multiple of the customization cost. The sheet shows Speed and Signature while masking is active, how long it lasts and what changes during the ten-minute venting period. Noisemaker dispensers are also available (pp. 134–135).

Fixed mounts, pintles, rings, aircraft door-gun rings, turrets and launch controls draw on the vehicle’s hardpoints and firmpoints. Hull Factor takes the place of Body where the rules call for it. In the payload editor, assign mounted weapons or ordnance to a numbered mount. The editor checks the printed class and the mount’s Weapon Value or ordnance weight limit. Review naval hardpoint allocation separately (pp. 135–143).

The sheet lists firing arcs and turret seating. Gear stowed inside a turret uses its internal CF once. Crewed and remote turrets have anti-aircraft and pop-up variants. A pop-up turret uses twice the cargo space and shows its stowed Signature. Mount conversions, smartlink integration, gyro-stabilization and uniform recoil adjustments are catalog choices. Use **Individual equipment** for different recoil settings by mount.

Reserve ammunition bins in 0.2 CF blocks. Put the ammunition itself in the payload so its weight and price appear with the carried weapons. On naval designs, factory torpedo tubes keep the printed count. An unlisted loading method stays unspecified. New tubes offer manual loading or autoloading. Racks, naval control stations, internal missile storage and external mounts are separate entries. Two Kingfishers fit in one heavy missile slot or torpedo tube (pp. 91, 136–142).

</details>

<details>
<summary>Air and water travel, seals and fuel</summary>

An amphibious package gives a bike or car a separate surface-water Speed and Handling modifier. Level 1 requires wheels. For underwater operation, check the vehicle’s depth rating and propulsion. Ballast tanks control depth and require an engine water seal. **Design upgrades…** offers depth increases for eligible vehicles, including Hull-rated submarines (pp. 115–116, 149).

Additional entry points are free up to the Body or Hull limit. Submarines and sealed cabins can have airlocks. Check the entry seals and the engine’s air supply for the intended depth. Cabin and engine seals, cabin overpressure, hovercraft water seals and life support are separate selections. Enter life support in blocks of ten person-hours (pp. 115–116, 132–133, 152).

The sheet shows how ratings change when hydrofoils, ducted waterjets or nuclear-powered electromagnetic ducted drives are engaged. For a flight deck, enter its length in meters and select any catapult, arrestor wire or angled-deck option. Check the aircraft’s size and runway requirements against the deck length. Other design options include tailhooks, STOL/VSTOL profiles, Structural Agility and setup/breakdown capability (pp. 116–119).

Aircraft floats affect Speed and Economy after upgrades. Drop tanks come in pairs, add fuel and use external mounting positions. The sheet shows performance with the tanks attached and after they’re jettisoned (pp. 149, 151–152).

Fuel expansion uses the units and electrical load costs on p. 115. If the original tank and the added storage use different units, the sheet lists the two capacities separately. SunCell solar power is a separate option.

</details>

<details>
<summary>Retrofit quotes and installed parts</summary>

In **Retrofit quote…**, choose one of the compatible parts and enter its quantity or rating. The 165 retrofit entries use the customization tables on pp. 122–155. A quote shows list and street prices for the parts, Availability and how much capacity will remain. Percentage prices use the vehicle’s list price before Street Index. A part uses the vehicle’s index or Availability only when the book says to use it.

If **Install** is disabled, the quote explains which requirement the design fails. A replacement rating must exceed the existing one, and the old equipment earns no credit toward the new part’s price or capacity. A missing Street Index still lets you install the part on the proposed design. If the GM supplies one, **GM Street Index override** saves it with the part.

Choose **Install**, then save the design. To change a quantity, open **Installed retrofits…**. Set it to zero to remove the part. External cargo mounts have their own capacity and a loaded Handling modifier. Their size limit depends on rated internal cargo after design upgrades and permanent fittings. Loading supplies doesn’t change that limit.

For each job, the quote and sheet cite the page that gives the required equipment, skill test and base time. The book gives no installation time for tires and includes torpedo storage in the time for installing the tubes. Successes on the Installation Test determine how long the work takes. Labor charges and a mechanic contact’s rates are settled during play.

</details>

<details>
<summary>Component tables and worked examples</summary>

The component catalog follows the tables on pp. 194–205. For example, the gasoline sports car has a 60 L tank in the table and a 40 L tank in the race-car example. The editor starts with 60 L.

The battery entry for “Cars: All Others” on p. 195 gives starting Acceleration as 6 minus Body. On a heavy chassis that can be zero or negative. The editor keeps the printed value and flags it. Raise Acceleration or choose another power plant before using the vehicle for movement.

Fuel units vary even across tables for the same engine type. Jet turbines use liters on p. 199 and bars on p. 200. Fuel cells use liters on p. 196, but the aircraft, hovercraft and submarine table on p. 197 uses Power Factors. Batteries and chemical rockets also use Power Factors. Methane is measured in bars and liquid fuel in liters.

Sail, nuclear and unpowered entries omit fuel or Economy where the table does. **Unpowered** costs zero power plant DP and uses the chassis Load. Ship and submarine entries retain the listed Hull, Bulwark, paired speeds and sonar ratings. Dedicated People Space appears separately.

The worked example for the Lockheed-Chenowth Light Strike Vehicle (pp. 111–113) comes to 169 DP, or ¥6,760 base and ¥13,520 on the street, with 5 CF and 45 kg remaining. The editor rejects the example’s ring and pintle together because they exceed the Body 2 chassis limit on p. 135. It also applies the Security modifier to Availability, which the example omits. The separate listing on p. 165 gives 4 CF and a price of ¥12,300. Those are the figures you’ll see in **Vehicle catalog…**.

For the Brickyard Beauty, p. 114 gives ¥210,300 before tires and ¥900 for the tires. Those figures add up to ¥211,200, or ¥633,600 at Street Index 3. The calculator uses those amounts even though the book prints different totals.

</details>

## Run from source

The Shop 2.0 is written in Visual Basic .NET. To open the desktop editor from source, install the .NET 10 SDK on Windows and run this command from the repository’s root folder.

```sh
dotnet run --project src/TheShop.Desktop
```

<details>
<summary>Calculate a saved design or look up catalog IDs</summary>

The command-line calculator reads the same stock design JSON that the editor saves. To try it, save the following as `stock.json` in the repository’s root folder.

```json
{
  "ChassisId": "suv",
  "PowerPlantId": "diesel",
  "StreetIndex": 1
}
```

```sh
dotnet run --project src/TheShop.Design -- --stock stock.json
```

Look under `Totals` in the JSON output. The base price is ¥10,500, with 18 CF and 1,000 kg remaining. To repeat the cargo upgrade from the editor, add a comma after `"StreetIndex": 1` and add `"Upgrades": {"CargoSteps": 5}` on the next line. Run the same command again.

To let the calculator apply the class and specialty defaults, omit `StreetIndex`. The catalog lists each chassis ID, compatible power plant IDs and their starting values and limits. These commands print the component, equipment and published vehicle catalogs as JSON.

```sh
dotnet run --project src/TheShop.Design -- --catalog
dotnet run --project src/TheShop.Design -- --equipment
dotnet run --project src/TheShop.Design -- --vehicles
```

Use `CatalogModifications` for catalog options. For example, `"CatalogModifications": [{"Id": "nitrous", "Quantity": 2}]` selects a rating 2 injector on a compatible engine. The functional upgrades in the Light Strike Vehicle example are `"Upgrades": {"OffRoadHandling": 1, "Acceleration": 2, "CargoSteps": 10, "LoadSteps": 3}`.

If you set `CargoCapacity` or `LoadCapacityKg` by hand, stay within the catalog limits and enter the upgrade cost in `Additions`. A catalog modification or automatic upgrade already includes its cost. Putting it in `Additions` as well charges you twice. Older stock files can omit `Upgrades`.

</details>

<details>
<summary>Calculate a design with your own component values</summary>

Use the manual format when a component or its limits fall outside the catalog. Save this example as `design.json` and run the calculator without `--stock`.

```json
{
  "ChassisDesignPoints": 40,
  "PowerPlantDesignPoints": 20,
  "ChassisMarkup": 0.4,
  "CargoCapacity": 6,
  "LoadCapacityKg": 70,
  "StreetIndex": 2,
  "Additions": [
    {
      "Name": "Example mount",
      "DesignPoints": 10,
      "CargoConsumed": 1,
      "LoadConsumedKg": 25
    }
  ]
}
```

```sh
dotnet run --project src/TheShop.Design -- design.json
```

The design totals 70 DP. With a markup of 0.4, that comes to ¥2,800 at base price or ¥5,600 at Street Index 2. The mount leaves 5 CF and 45 kg available.

Enter cargo and load after capacity upgrades but before subtracting what the additions use. Include the DP for those upgrades in `Additions`. Use `DirectCostNuyen` on an addition only for a separate nuyen charge. The optional `MarkupAdjustment` adds to `ChassisMarkup`. In this format, `StreetIndex` is required and applies to the full base price.

The calculator checks space and weight. You’ll need to check component compatibility and upgrade limits yourself and work out Availability.

</details>

<details>
<summary>Read the original data in a .shp file</summary>

Replace the example path with the path to your save file.

```sh
dotnet run --project src/TheShop.Import -- "path/to/vehicle.shp"
```

The command prints the original `Shop v1.40` record as JSON, including the vehicle name, chassis, engine, seating, entry points, markups and modifications. It keeps the source book names and identifies the records as *Rigger 2* data. To produce a stock design the calculator can use, import the `.shp` file in the desktop editor and save it there.

</details>

<details>
<summary>Tests and Windows releases</summary>

Run the rules audit from the repository’s root folder.

```sh
dotnet run --project tests/TheShop.Rules.Audit -c Release
```

The audit compares electronics ratings and turret variants with values transcribed from the book. It checks selected prices and prerequisites, calculates all 379 stock combinations and saves and reloads them as JSON. The stock and retrofit checks can catch inconsistent results. They don’t independently verify every formula or combination.

The [Windows build][workflow] checks how the editor handles invalid input and missing retrofit prerequisites. It also tests overwriting and reopening a save, importing an old vehicle and exporting a sheet. Once Setup is built, the tests install the program on Windows and check its shortcuts and six-second splash screen. They remove a program library to test repair, then check that saved designs survive reinstallation and removal. The tests don’t cover every Windows release or upgrades from earlier versions of The Shop.

The workflow runs when relevant files change on `main` or in a pull request. You can also start it manually. A build on `main` or a pull request from a `release/` branch can publish a new version. If the version already exists, the normal build leaves its downloads in place. Other non-draft pull requests keep a test package named `The-Shop-2.0-Windows-x64` for one day. [GitHub Releases][releases] stores the public downloads separately.

The [November 11 audit][audit], [November 29 catalog audit][catalog-audit] and [follow-up checks][follow-up] record what was tested and what changed.

</details>

## Original program and source archives

James Ojaste credited David Taylor with entering most of the original chassis and engine data. Nullsheen arranged the later move to Visual Basic 6.

[Shop142s.zip][vb-source] contains the original source. Open `Shop.vbp` for the project, `Evaluate.bas` for the calculations or `FileOps.bas` for the save format and HTML export. [ShopWindows10.zip][vb-installer] contains the old VB6 installer, including `Shop6.exe`, the runtime and the *Rigger 2* data files. Both archives are preserved as supplied. The source archive contains no license file.

[installer]: https://github.com/RHabenicht/The-Shop-2.0/releases/download/v2.0.0/The-Shop-2.0-Setup-x64.exe
[mirror]: https://sourceforge.net/projects/the-shop-nightlife/files/v2.0.0/The-Shop-2.0-Setup-x64.exe/download
[zip]: https://github.com/RHabenicht/The-Shop-2.0/releases/download/v2.0.0/The-Shop-2.0.0-Windows-x64-Installer.zip
[install-notes]: https://github.com/RHabenicht/The-Shop-2.0/blob/main/installer/INSTALL.txt
[coverage]: https://github.com/RHabenicht/The-Shop-2.0/blob/main/docs/RIGGER_3_REVISED_COVERAGE.md
[workflow]: https://github.com/RHabenicht/The-Shop-2.0/actions/workflows/windows.yml
[releases]: https://github.com/RHabenicht/The-Shop-2.0/releases
[audit]: https://github.com/RHabenicht/The-Shop-2.0/blob/main/docs/AUDIT_2026-11-11.md
[catalog-audit]: https://github.com/RHabenicht/The-Shop-2.0/blob/main/docs/AUDIT_2026-11-29.md
[follow-up]: https://github.com/RHabenicht/The-Shop-2.0/blob/main/docs/AUDIT_2026-11-30_CONTINUATION.md
[vb-source]: https://github.com/RHabenicht/The-Shop-2.0/blob/main/legacy/Shop142s.zip
[vb-installer]: https://github.com/RHabenicht/The-Shop-2.0/blob/main/legacy/ShopWindows10.zip
