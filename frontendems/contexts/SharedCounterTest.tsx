import React from 'react';
import { View, Text, TouchableOpacity } from 'react-native';

type Props = {
  count: number;
  incrementCount: () => void;
  decrementCount: () => void;
  resetCount: () => void;
  styles: any; // pass styles object from parent
  description?: string;
  title?: string;
};

export default function SharedCounter({
  count,
  incrementCount,
  decrementCount,
  resetCount,
  styles,
  description = 'This counter is shared across all tabs! Try switching to Predict tab.',
  title = '📊 Shared Counter Demo'
}: Props) {
  return (
    <View style={styles.counterContainer}>
      <Text style={styles.counterTitle}>{title}</Text>
      <View style={styles.counterControls}>
        <TouchableOpacity style={styles.counterButton} onPress={decrementCount}>
          <Text style={styles.counterButtonText}>-</Text>
        </TouchableOpacity>
        <Text style={styles.counterValue}>{count}</Text>
        <TouchableOpacity style={styles.counterButton} onPress={incrementCount}>
          <Text style={styles.counterButtonText}>+</Text>
        </TouchableOpacity>
        <TouchableOpacity style={styles.resetButton} onPress={resetCount}>
          <Text style={styles.resetButtonText}>Reset</Text>
        </TouchableOpacity>
      </View>
      <Text style={styles.counterDescription}>{description}</Text>
    </View>
  );
}