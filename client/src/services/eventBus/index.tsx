import { useEffect, useState } from 'react'

export interface EventData {
  [key: string]: any
}

export class EventBus {
  subscribers: Record<string, Function[]> = {}
  cache: Record<string, EventData> = {}

  public publish(eventName: string, data?: EventData) {
    if (!this.subscribers[eventName]) {
      return
    }

    const cachedData = this.cache[eventName]
    if (cachedData && JSON.stringify(cachedData) === JSON.stringify(data)) {
      return
    }

    if (data) {
      this.cache[eventName] = data
    }
    this.subscribers[eventName].forEach((subscriber) => subscriber(data))
  }

  public subscribe(eventName: string, callback: (data?: EventData) => void) {
    if (!this.subscribers[eventName]) {
      this.subscribers[eventName] = []
    }

    this.subscribers[eventName].push(callback)

    return () => {
      this.unsubscribe(eventName, callback)
    }
  }

  public unsubscribe(eventName: string, callback: (data?: EventData) => void) {
    if (!this.subscribers[eventName]) {
      return
    }

    const index = this.subscribers[eventName].indexOf(callback)
    if (index >= 0) {
      this.subscribers[eventName].splice(index, 1)
    }
  }
}

export const useEventBus = () => {
  const [eventBus] = useState(new EventBus())

  useEffect(() => {
    return () => {
      Object.keys(eventBus.subscribers).forEach((eventName) => {
        eventBus.subscribers[eventName] = []
      })

      eventBus.cache = {}
    }
  }, [eventBus])

  return eventBus
}
