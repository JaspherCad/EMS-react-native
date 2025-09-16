import React, { useContext } from 'react';
import { View, Text, StyleSheet, ScrollView } from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';
import { AuthContext } from '../../contexts/AuthContext';
import ActiveUsersComponent from '../../components/ActiveUsersComponent';

export default function SeeActiveUsersScreen() {
  const { 
    authState, 
    userCount, 
    isSignalRConnected, 
    signalRConnectionState 
  } = useContext(AuthContext);

  return (
    <SafeAreaView style={styles.container}>
      <ScrollView style={styles.scrollView}>
        {/* Header Section */}
        <View style={styles.headerSection}>
          <Text style={styles.screenTitle}>Real-Time Active Users</Text>
          <Text style={styles.screenSubtitle}>
            Monitor who's currently online in the EMS system
          </Text>
        </View>

        {/* Connection Status Card */}
        <View style={styles.statusCard}>
          <Text style={styles.statusTitle}>Connection Status</Text>
          <View style={styles.statusRow}>
            <View style={[
              styles.statusIndicator, 
              { backgroundColor: isSignalRConnected ? '#28a745' : '#dc3545' }
            ]} />
            <Text style={styles.statusText}>
              SignalR: {signalRConnectionState}
            </Text>
          </View>
          <View style={styles.statusRow}>
            <View style={[
              styles.statusIndicator, 
              { backgroundColor: authState.signedIn ? '#28a745' : '#6c757d' }
            ]} />
            <Text style={styles.statusText}>
              Auth: {authState.signedIn ? 'Signed In' : 'Not Signed In'}
            </Text>
          </View>
          <View style={styles.statusRow}>
            <View style={[styles.statusIndicator, { backgroundColor: '#007bff' }]} />
            <Text style={styles.statusText}>
              Total Active Users: {userCount}
            </Text>
          </View>
        </View>

        {/* Quick Stats */}
        <View style={styles.quickStats}>
          <Text style={styles.quickStatsTitle}>Quick Info</Text>
          <Text style={styles.quickStatsText}>
            • Your ID: {authState.id || 'Not available'}
          </Text>
          <Text style={styles.quickStatsText}>
            • Your Email: {authState.username || 'Not available'}
          </Text>
          <Text style={styles.quickStatsText}>
            • Connection State: {signalRConnectionState}
          </Text>
          <Text style={styles.quickStatsText}>
            • Real-time Updates: {isSignalRConnected ? 'Active' : 'Inactive'}
          </Text>
        </View>

        {/* Main Active Users Component */}
        <View style={styles.activeUsersContainer}>
          <ActiveUsersComponent />
        </View>
      </ScrollView>
    </SafeAreaView>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#f8f9fa',
  },
  scrollView: {
    flex: 1,
  },
  headerSection: {
    padding: 20,
    backgroundColor: 'white',
    borderBottomWidth: 1,
    borderBottomColor: '#e9ecef',
  },
  screenTitle: {
    fontSize: 24,
    fontWeight: 'bold',
    color: '#343a40',
    textAlign: 'center',
  },
  screenSubtitle: {
    fontSize: 16,
    color: '#6c757d',
    textAlign: 'center',
    marginTop: 8,
  },
  statusCard: {
    backgroundColor: 'white',
    margin: 16,
    padding: 16,
    borderRadius: 8,
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 2 },
    shadowOpacity: 0.1,
    shadowRadius: 4,
    elevation: 3,
  },
  statusTitle: {
    fontSize: 18,
    fontWeight: 'bold',
    color: '#343a40',
    marginBottom: 12,
  },
  statusRow: {
    flexDirection: 'row',
    alignItems: 'center',
    marginBottom: 8,
  },
  statusIndicator: {
    width: 10,
    height: 10,
    borderRadius: 5,
    marginRight: 10,
  },
  statusText: {
    fontSize: 14,
    color: '#343a40',
  },
  quickStats: {
    backgroundColor: 'white',
    margin: 16,
    marginTop: 0,
    padding: 16,
    borderRadius: 8,
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 2 },
    shadowOpacity: 0.1,
    shadowRadius: 4,
    elevation: 3,
  },
  quickStatsTitle: {
    fontSize: 18,
    fontWeight: 'bold',
    color: '#343a40',
    marginBottom: 12,
  },
  quickStatsText: {
    fontSize: 14,
    color: '#6c757d',
    marginBottom: 6,
    paddingLeft: 4,
  },
  activeUsersContainer: {
    flex: 1,
    margin: 16,
    marginTop: 0,
    borderRadius: 8,
    overflow: 'hidden',
    backgroundColor: 'white',
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 2 },
    shadowOpacity: 0.1,
    shadowRadius: 4,
    elevation: 3,
  },
});