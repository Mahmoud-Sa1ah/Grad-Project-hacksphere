// Hacker Titles System [0x9]
// Titles are earned based on labs completed.

export interface HackerTitle {
    title: string;
    color: string;           // Tailwind text color class
    badgeClass: string;      // Tailwind bg + text classes for the badge pill
    minRooms: number;
    maxRooms: number | null;
    hexCode: string;         // The hacker-style short code shown next to the title
}

export const HACKER_TITLES: HackerTitle[] = [
    {
        title: 'Newbie',
        hexCode: '[0x0]',
        color: 'text-gray-400',
        badgeClass: 'bg-gray-500/20 text-gray-400 border border-gray-500/30',
        minRooms: 0, maxRooms: 0
    },
    {
        title: 'Script Kiddie',
        hexCode: '[0x1]',
        color: 'text-blue-400',
        badgeClass: 'bg-blue-500/20 text-blue-400 border border-blue-500/30',
        minRooms: 1, maxRooms: 2
    },
    {
        title: 'Recon Ghost',
        hexCode: '[0x2]',
        color: 'text-cyan-400',
        badgeClass: 'bg-cyan-500/20 text-cyan-400 border border-cyan-500/30',
        minRooms: 3, maxRooms: 5
    },
    {
        title: 'Packet Priest',
        hexCode: '[0x3]',
        color: 'text-indigo-400',
        badgeClass: 'bg-indigo-500/20 text-indigo-400 border border-indigo-500/30',
        minRooms: 6, maxRooms: 9
    },
    {
        title: 'Shell Whisperer',
        hexCode: '[0x4]',
        color: 'text-purple-400',
        badgeClass: 'bg-purple-500/20 text-purple-400 border border-purple-500/30',
        minRooms: 10, maxRooms: 14
    },
    {
        title: 'Exploit Artisan',
        hexCode: '[0x5]',
        color: 'text-orange-400',
        badgeClass: 'bg-orange-500/20 text-orange-400 border border-orange-500/30',
        minRooms: 15, maxRooms: 19
    },
    {
        title: 'Heap Corruptor',
        hexCode: '[0x6]',
        color: 'text-red-400',
        badgeClass: 'bg-red-500/20 text-red-400 border border-red-500/30',
        minRooms: 20, maxRooms: 29
    },
    {
        title: 'Root Hunter',
        hexCode: '[0x7]',
        color: 'text-rose-400',
        badgeClass: 'bg-rose-500/20 text-rose-400 border border-rose-500/30',
        minRooms: 30, maxRooms: 49
    },
    {
        title: 'Binary Phantom',
        hexCode: '[0x8]',
        color: 'text-pink-400',
        badgeClass: 'bg-pink-500/20 text-pink-400 border border-pink-500/30',
        minRooms: 50, maxRooms: 79
    },
    {
        title: 'Zero-Day Oracle',
        hexCode: '[0x9]',
        color: 'text-yellow-400',
        badgeClass: 'bg-gradient-to-r from-yellow-500/30 to-orange-500/30 text-yellow-300 border border-yellow-500/40',
        minRooms: 80, maxRooms: null
    }
];

/**
 * Returns the hacker title for the given number of completed rooms.
 */
export function getHackerTitle(completedRooms: number): HackerTitle {
    for (let i = HACKER_TITLES.length - 1; i >= 0; i--) {
        const t = HACKER_TITLES[i];
        if (completedRooms >= t.minRooms) {
            return t;
        }
    }
    return HACKER_TITLES[0];
}

/**
 * Returns the next hacker title the user needs to progress to.
 */
export function getNextTitle(completedRooms: number): HackerTitle | null {
    const current = getHackerTitle(completedRooms);
    const idx = HACKER_TITLES.findIndex(t => t.title === current.title);
    return HACKER_TITLES[idx + 1] ?? null;
}
