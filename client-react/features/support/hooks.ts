import { After, AfterAll, Before, BeforeAll } from '@cucumber/cucumber'
import { chromium } from 'playwright'
import { createServer, type ViteDevServer } from 'vite'
import type { CalorieWorld } from './world.ts'

let server: ViteDevServer
let browser: Awaited<ReturnType<typeof chromium.launch>>

// The SPA runs in mock mode (.env.test): MSW answers its API calls in the browser.
BeforeAll(async () => {
  server = await createServer({ mode: 'test', server: { port: 5174, strictPort: true } })
  await server.listen()
  browser = await chromium.launch()
})

AfterAll(async () => {
  await browser?.close()
  await server?.close()
})

Before(async function (this: CalorieWorld) {
  this.browser = browser
  this.context = await browser.newContext()
  this.page = await this.context.newPage()
})

After(async function (this: CalorieWorld) {
  await this.context?.close()
})
