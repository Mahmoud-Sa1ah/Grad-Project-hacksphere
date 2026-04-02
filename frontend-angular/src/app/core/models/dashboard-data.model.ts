export interface DashboardData {
    recentScans: Array<{
        scanId: number;
        toolName: string;
        toolSlug: string;
        target: string;
        createdAt: string;
        hasAISummary: boolean;
    }>;
    activeScans?: Array<{
        scanId: number;
        toolId: number;
        toolName: string;
        toolSlug: string;
        target: string;
        createdAt: string;
        status: string;
        containerId: string;
    }>;
    activityFeed: Array<{
        type: string;
        message: string;
        time: string;
        createdAt: string;
    }>;
    unreadNotifications: number;
    launcherStatus: {
        isOnline: boolean;
        status: string;
    };
    statistics: {
        totalScans: number;
        totalLabs: number;
        scansChange: number;
        vulnerabilitiesFound: number;
        vulnerabilitiesChange: number;
        toolsUsed: number;
        toolsUsedChange: number;
        activeUsers: number;
    };
    toolCategoryUsage: Array<{
        category: string;
        usage: number;
        tools: number;
    }>;
    systemHealthData: Array<{
        time: string;
        value: number;
    }>;
}
