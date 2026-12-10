import { setWorldConstructor, World } from '@cucumber/cucumber'
import type { Browser, BrowserContext, Page } from 'playwright'

export const BASE_URL = 'http://localhost:5174'

export class CalorieWorld extends World {
  browser!: Browser
  context!: BrowserContext
  page!: Page
  /** The message of the last confirmation dialog the page asked. */
  confirmation?: string
}

setWorldConstructor(CalorieWorld)

/** The card of an intake on « Journée », found by the name of its food. */
export const foodCard = (world: CalorieWorld, food: string) => world.page.getByRole('article', { name: food, exact: true })
