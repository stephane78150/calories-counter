# Calorie counter

Daily tracking of what is eaten, the hunger felt and the physical activity, as part of a diet.

## Language

**Food**:
Entry of the reference list, a dish or ingredient eaten regularly, with its calories, protein, carbs, fat and fiber.
_Avoid_: Dish, ingredient, product

**Weighed food**:
Food counted in grams, weighed dry (before cooking) when it gets cooked.

**Volume food**:
Food counted in milliliters, such as a mug of milk. Its nutritional values are per 100 ml, as a Weighed food's are per 100 g.

**Default quantity**:
The quantity of a Food that the entry of an Intake starts from: 100 g, 250 ml, 1 piece.

**Counted food**:
Food counted in whole units or fractions, such as an egg or a yogurt.
_Avoid_: Portion

**Day**:
The record of one date: its intakes, activity, exercise expenditure and hunger note. The aggregate root for these values: it enforces their rules, and nothing else changes them.
_Avoid_: Journal entry, record

**Nutritional values**:
The calories, protein, carbs, fat and fiber of a food, or of an intake or a day. They scale with the quantity and add up.

**Meal**:
One of the four moments of a day: breakfast, lunch, dinner, snack.

**Intake**:
A quantity of a food taken at a meal. It points to its Food: its nutritional values follow the Food's current values, and deleting the Food deletes the Intake.
_Avoid_: Line, entry

**Off-list intake**:
Intake with no reference food, described by a label and estimated values that it keeps.
_Avoid_: Cheat, extra

**Hunger note**:
Free comment on the hunger felt during a day.
_Avoid_: Hunger level, score

**Activity**:
The swimming minutes and the step count of a day.

**Exercise expenditure**:
Estimate of the calories burned by the activity of a day.
_Avoid_: Calories burned, balance

**History**:
Day-by-day summary: calories eaten, exercise expenditure and hunger note.
