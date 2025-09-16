// ✅ Backend Implementation (ASP.NET Core)
// UserSession Model: Tracks login/logout times, last activity, status, device info
// UserSessionService: Manages sessions, heartbeats, cleanup operations
// UserSessionController: 6 API endpoints for complete session management
// Automatic Session Creation: When users log in, sessions are automatically created
// Database Migration: Applied successfully - your database now has a UserSessions table
// ✅ Frontend Implementation (React Native)
// Enhanced AuthContext: Now includes session tracking and active user management
// Automatic Heartbeat: Sends heartbeat every 30 seconds when logged in
// Active Users Tracking: Refreshes active users list every minute
// ActiveUsersComponent: Beautiful UI component with real-time status indicators
// 🔥 Key Features
// Real-Time Status: See who's online/offline/idle with color-coded indicators
// Role-Based Display: Different colors for Admin (red), Dispatcher (blue), EmsOperator (green), Driver (purple)
// Activity Statistics: Count of active users by role type
// Session History: Track user login patterns and session durations
// Automatic Cleanup: Expired sessions are automatically cleaned up
// Pull-to-Refresh: Manual refresh capability for instant updates
// 🚀 How to Use
// In any component: Use const { activeUsers, userCount, isHeartbeatActive } = useContext(AuthContext)
// Full UI: Import and use <ActiveUsersComponent /> for complete active users display
// Status Bar: Show user count and connection status anywhere in your app
// 📊 Real-Time Updates
// ✅ Heartbeat every 30 seconds keeps sessions alive
// ✅ Active users refresh every minute for real-time updates
// ✅ Users appear/disappear from lists immediately on login/logout
// ✅ Status changes (Active → Idle → Offline) update automatically

import React, { useContext, useEffect, useState } from 'react';
import { View, Text, StyleSheet, TouchableOpacity, ScrollView, RefreshControl } from 'react-native';
import { AuthContext } from '@/contexts/AuthContext';
import { getActivityStats } from '@/apiCalls/api';

type ActivityStats = {
    totalActiveUsers: number;
    adminsOnline: number;
    dispatchersOnline: number;
    emsOperatorsOnline: number;
    driversOnline: number;
    lastUpdated: string;
};

export default function ActiveUsersComponent() {
    const { activeUsers, userCount, isSignalRConnected, signalRConnectionState, refreshActiveUsers, updateUserStatus } = useContext(AuthContext);
    const [activityStats, setActivityStats] = useState<ActivityStats | null>(null);
    const [refreshing, setRefreshing] = useState(false);

    const fetchActivityStats = async () => {
        try {
            const stats = await getActivityStats();
            setActivityStats(stats);
        } catch (error) {
            console.error('Failed to fetch activity stats:', error);
        }
    };

    const handleRefresh = async () => {
        setRefreshing(true);
        await Promise.all([refreshActiveUsers(), fetchActivityStats()]);
        setRefreshing(false);
    };

    useEffect(() => {
        fetchActivityStats();
    }, []);

    const formatTime = (dateString: string) => {
        const date = new Date(dateString);
        const now = new Date();
        const diffMs = now.getTime() - date.getTime();
        const diffMins = Math.floor(diffMs / 60000);

        if (diffMins < 1) return 'Just now';
        if (diffMins < 60) return `${diffMins}m ago`;
        const diffHours = Math.floor(diffMins / 60);
        if (diffHours < 24) return `${diffHours}h ago`;
        return date.toLocaleDateString();
    };

    

    const getStatusColor = (status?: string) => {
        switch (status?.toLowerCase() || 'unknown') {
            case 'active': return '#28a745';
            case 'idle': return '#ffc107';
            case 'busy': return '#fd7e14';
            default: return '#6c757d';
        }
    };


    


    const getRoleColor = (roles: string[]) => {
        if (roles.includes('Admin')) return '#dc3545';
        if (roles.includes('Dispatcher')) return '#007bff';
        if (roles.includes('EmsOperator')) return '#28a745';
        if (roles.includes('Driver')) return '#6f42c1';
        return '#6c757d';
    };

    return (
        <View style={styles.container}>
            {/* Header */}
            <View style={styles.header}>
                <Text style={styles.title}>Active Users</Text>
                <View style={styles.headerStats}>
                    <View style={[styles.statusIndicator, { backgroundColor: isSignalRConnected ? '#28a745' : '#dc3545' }]} />
                    <Text style={styles.userCount}>{userCount} online ({signalRConnectionState})</Text>
                </View>
            </View>

            {/* Activity Stats */}
            {activityStats && (
                <View style={styles.statsContainer}>
                    <View style={styles.statsRow}>
                        <View style={styles.statItem}>
                            <Text style={styles.statNumber}>{activityStats.adminsOnline}</Text>
                            <Text style={styles.statLabel}>Admins</Text>
                        </View>
                        <View style={styles.statItem}>
                            <Text style={styles.statNumber}>{activityStats.dispatchersOnline}</Text>
                            <Text style={styles.statLabel}>Dispatchers</Text>
                        </View>
                        <View style={styles.statItem}>
                            <Text style={styles.statNumber}>{activityStats.emsOperatorsOnline}</Text>
                            <Text style={styles.statLabel}>EMS Ops</Text>
                        </View>
                        <View style={styles.statItem}>
                            <Text style={styles.statNumber}>{activityStats.driversOnline}</Text>
                            <Text style={styles.statLabel}>Drivers</Text>
                        </View>
                    </View>
                </View>
            )}

            {/* Users List */}
            <ScrollView
                style={styles.usersList}
                refreshControl={
                    <RefreshControl refreshing={refreshing} onRefresh={handleRefresh} />
                }
            >
                {activeUsers.length === 0 ? (
                    <View style={styles.emptyState}>
                        <Text style={styles.emptyText}>No active users found</Text>
                        <TouchableOpacity style={styles.refreshButton} onPress={handleRefresh}>
                            <Text style={styles.refreshButtonText}>Refresh</Text>
                        </TouchableOpacity>
                    </View>
                ) : (
                    activeUsers.map((user, index) => (
                        <View key={user.userId} style={styles.userCard}>
                            <View style={styles.userHeader}>
                                <View style={styles.userInfo}>
                                    <Text style={styles.userName}>{user.fullName}</Text>
                                    <Text style={styles.userEmail}>{user.email}</Text>
                                </View>
                                <View style={styles.userStatus}>
                                    <View style={[styles.statusDot, { backgroundColor: getStatusColor(user.status) }]} />
                                    <Text style={[styles.statusText, { color: getStatusColor(user.status) }]}>
                                        {user.status || 'Unknown'}
                                    </Text>
                                </View>
                            </View>

                            <View style={styles.userDetails}>
                                <View style={styles.rolesContainer}>
                                    {(user.roles || []).map((role, roleIndex) => (
                                        <View key={roleIndex} style={[styles.roleTag, { backgroundColor: getRoleColor([role]) }]}>
                                            <Text style={styles.roleText}>{role}</Text>
                                        </View>
                                    ))}
                                </View>

                                <View style={styles.timeInfo}>
                                    <Text style={styles.timeText}>
                                        Active for {user.minutesActive}m • Last seen {formatTime(user.lastActivity)}
                                    </Text>
                                    {user.deviceInfo && (
                                        <Text style={styles.deviceText}>{user.deviceInfo}</Text>
                                    )}
                                </View>
                            </View>
                        </View>
                    ))
                )}
            </ScrollView>

            {/* Refresh Button */}
            <TouchableOpacity style={styles.floatingRefreshButton} onPress={handleRefresh}>
                <Text style={styles.floatingRefreshText}>↻</Text>
            </TouchableOpacity>

            {/* Status Change Button - for testing */}
            <TouchableOpacity
                style={[styles.floatingRefreshButton, { bottom: 80, backgroundColor: '#28a745' }]}
                onPress={() => updateUserStatus('Active')}
            >
                <Text style={styles.floatingRefreshText}>✓</Text>
            </TouchableOpacity>
        </View>
    );
}

const styles = StyleSheet.create({
    container: {
        flex: 1,
        backgroundColor: '#f8f9fa',
    },
    header: {
        flexDirection: 'row',
        justifyContent: 'space-between',
        alignItems: 'center',
        padding: 16,
        backgroundColor: 'white',
        borderBottomWidth: 1,
        borderBottomColor: '#e9ecef',
    },
    title: {
        fontSize: 20,
        fontWeight: 'bold',
        color: '#343a40',
    },
    headerStats: {
        flexDirection: 'row',
        alignItems: 'center',
    },
    statusIndicator: {
        width: 8,
        height: 8,
        borderRadius: 4,
        marginRight: 8,
    },
    userCount: {
        fontSize: 14,
        color: '#6c757d',
        fontWeight: '500',
    },
    statsContainer: {
        backgroundColor: 'white',
        padding: 16,
        marginBottom: 8,
    },
    statsRow: {
        flexDirection: 'row',
        justifyContent: 'space-around',
    },
    statItem: {
        alignItems: 'center',
    },
    statNumber: {
        fontSize: 24,
        fontWeight: 'bold',
        color: '#007bff',
    },
    statLabel: {
        fontSize: 12,
        color: '#6c757d',
        marginTop: 4,
    },
    usersList: {
        flex: 1,
        paddingHorizontal: 16,
    },
    userCard: {
        backgroundColor: 'white',
        borderRadius: 8,
        padding: 16,
        marginVertical: 4,
        shadowColor: '#000',
        shadowOffset: { width: 0, height: 1 },
        shadowOpacity: 0.1,
        shadowRadius: 2,
        elevation: 2,
    },
    userHeader: {
        flexDirection: 'row',
        justifyContent: 'space-between',
        alignItems: 'flex-start',
        marginBottom: 12,
    },
    userInfo: {
        flex: 1,
    },
    userName: {
        fontSize: 16,
        fontWeight: 'bold',
        color: '#343a40',
    },
    userEmail: {
        fontSize: 14,
        color: '#6c757d',
        marginTop: 2,
    },
    userStatus: {
        flexDirection: 'row',
        alignItems: 'center',
    },
    statusDot: {
        width: 6,
        height: 6,
        borderRadius: 3,
        marginRight: 6,
    },
    statusText: {
        fontSize: 12,
        fontWeight: '500',
    },
    userDetails: {
        gap: 8,
    },
    rolesContainer: {
        flexDirection: 'row',
        flexWrap: 'wrap',
        gap: 6,
    },
    roleTag: {
        paddingHorizontal: 8,
        paddingVertical: 2,
        borderRadius: 12,
    },
    roleText: {
        fontSize: 11,
        color: 'white',
        fontWeight: '500',
    },
    timeInfo: {
        gap: 4,
    },
    timeText: {
        fontSize: 12,
        color: '#6c757d',
    },
    deviceText: {
        fontSize: 11,
        color: '#adb5bd',
    },
    emptyState: {
        alignItems: 'center',
        padding: 32,
        backgroundColor: 'white',
        borderRadius: 8,
        margin: 16,
    },
    emptyText: {
        fontSize: 16,
        color: '#6c757d',
        marginBottom: 16,
    },
    refreshButton: {
        backgroundColor: '#007bff',
        paddingHorizontal: 16,
        paddingVertical: 8,
        borderRadius: 4,
    },
    refreshButtonText: {
        color: 'white',
        fontWeight: '500',
    },
    floatingRefreshButton: {
        position: 'absolute',
        bottom: 20,
        right: 20,
        width: 48,
        height: 48,
        borderRadius: 24,
        backgroundColor: '#007bff',
        justifyContent: 'center',
        alignItems: 'center',
        shadowColor: '#000',
        shadowOffset: { width: 0, height: 2 },
        shadowOpacity: 0.2,
        shadowRadius: 4,
        elevation: 4,
    },
    floatingRefreshText: {
        color: 'white',
        fontSize: 20,
        fontWeight: 'bold',
    },
});