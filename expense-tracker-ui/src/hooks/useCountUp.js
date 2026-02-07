import { useEffect, useState, useRef } from "react";

export default function useCountUp(value, duration = 500) {
  const [displayValue, setDisplayValue] = useState(0);
  const prevValue = useRef(0);

  useEffect(() => {
    const startValue = prevValue.current;
    const endValue = Number(value) || 0;

    if (startValue === endValue) return;

    const range = endValue - startValue;
    const steps = Math.min(Math.abs(range), 60); // Max 60 steps
    const stepTime = Math.max(duration / steps, 16);
    const increment = range / steps;

    let current = startValue;
    let stepCount = 0;

    const counter = setInterval(() => {
      stepCount++;
      current = startValue + increment * stepCount;

      if (
        (range > 0 && current >= endValue) ||
        (range < 0 && current <= endValue)
      ) {
        setDisplayValue(endValue);
        prevValue.current = endValue;
        clearInterval(counter);
      } else {
        setDisplayValue(Math.round(current));
      }
    }, stepTime);

    return () => clearInterval(counter);
  }, [value, duration]);

  return displayValue;
}
