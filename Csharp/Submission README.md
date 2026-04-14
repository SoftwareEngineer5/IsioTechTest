# Assumptions

- If SellIn == 0, this means that the item can still be sold in date on the current day, i.e. it's not yet out of date
- Aged Brie will depreciate like a regular item once it's passed it's sell in date (as it does still have this property)

I would have checked these assumptions with the PM in a real project.

# Extension

I noticed that the business logic requirement stated that the max quality is always 40, but this wasn't enforced in the provided inputs.

I decided to add an EnforceValidItems method to correct this, as this balances respecting the provided data and the business requirements.

I've also added console logging for visibility of this change.
