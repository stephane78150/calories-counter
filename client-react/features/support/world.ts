import { setWorldConstructor, World } from '@cucumber/cucumber'
import type { Browser, BrowserContext, Page } from 'playwright'

export const BASE_URL = 'http://localhost:5174'

export class CalorieWorld extends World {
  browser!: Browser
  context!: BrowserContext
  page!: Page
}

setWorldConstructor(CalorieWorld)
