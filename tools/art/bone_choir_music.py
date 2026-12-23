"""
Bone Choir's music (DarkWorld/Tunes/BoneChoir*.ogg): original, written and played by this script. Needs numpy and ffmpeg.

The tune is built like the story. Every bar is three beats and a rest. In the rooms it never gets home: the last bar hangs
on the dominant and it starts over. On the stage it's the same tune, slower, for choir and organ, hanging the same way.
Only at the fountain does it have its last page: the tonic, and then a bar of silence.
Everything is mixed round in a circle (tails and echo too), so the end runs into the start.
"""
import os, subprocess, sys
import numpy as np

SR = 44100
rng = np.random.default_rng(4)
NOTE = {n: i for i, n in enumerate(('C', 'C#', 'D', 'D#', 'E', 'F', 'F#', 'G', 'G#', 'A', 'Bb', 'B'))}


def hz(name):
    return 440 * 2 ** ((NOTE[name[:-1]] + 12 * (int(name[-1]) + 1) - 69) / 12)


def env(n, attack, release):
    e = np.ones(n)
    a, r = min(n, int(attack * SR)), min(n, int(release * SR))
    e[:a] *= np.linspace(0, 1, a)
    e[n - r:] *= np.linspace(1, 0, r) ** 1.5
    return e


# ---- the instruments: (frequency, seconds) to samples
FORMANTS = {'ah': ((750, 1., 110), (1150, .55, 130), (2700, .18, 200)), 'oo': ((330, 1., 80), (800, .3, 110), (2300, .05, 200))}


def choir(f, secs, vowel='ah', voices=3):
    """A few people on one note, none of them quite together."""
    n = int((secs + .25) * SR)
    t = np.arange(n) / SR
    out = np.zeros(n)
    for _ in range(voices):
        wobble = .0045 * np.sin(2 * np.pi * rng.uniform(4.8, 5.8) * t + rng.uniform(0, 6)) * np.clip(t / .4, 0, 1)
        phase = 2 * np.pi * np.cumsum(f * rng.uniform(.996, 1.004) * (1 + wobble)) / SR
        for h in range(1, int(min(28, 5000 / f)) + 1):
            loud = sum(a / (1 + ((h * f - c) / (w * 1.6)) ** 2) for c, a, w in FORMANTS[vowel]) + .02
            out += loud / h ** .5 * np.sin(h * phase + rng.uniform(0, 6))
    return out / voices * env(n, .09, .3) * .5


def bone(f, secs):
    """A xylophone, of the obvious material."""
    n = int(.5 * SR)
    t = np.arange(n) / SR
    out = np.sin(2 * np.pi * f * t) * np.exp(-t * 11) + .45 * np.sin(2 * np.pi * f * 3.93 * t) * np.exp(-t * 26) + .2 * np.sin(2 * np.pi * f * 9.2 * t) * np.exp(-t * 60)
    return out * env(n, .001, .05)


def pluck(f, secs):
    n = int((secs + .15) * SR)
    t = np.arange(n) / SR
    out = sum(np.sin(2 * np.pi * f * h * t) / h ** 1.3 * np.exp(-t * (3 + h * 1.6)) for h in range(1, 9))
    return out * env(n, .003, .1)


def pulse(f, secs):
    """An old console's lead: a narrow pulse, band-limited."""
    n = int(secs * SR)
    t = np.arange(n) / SR
    wob = f * t + .0009 * f * np.sin(2 * np.pi * 5.5 * t) * np.clip(t * 3 - .5, 0, 1) / 5.5
    out = sum(np.sin(np.pi * h * .25) / h * np.cos(2 * np.pi * h * wob) for h in range(1, int(min(24, 9000 / f)) + 1))
    return out * env(n, .004, .06) * np.exp(-t * 1.1)


def organ(f, secs):
    n = int((secs + .1) * SR)
    t = np.arange(n) / SR
    out = sum(a * np.sin(2 * np.pi * f * h * t) for h, a in ((.5, .5), (1, 1), (2, .6), (3, .25), (4, .3), (6, .1), (8, .1)))
    return out * env(n, .03, .12)


def musicbox(f, secs):
    n = int(2.2 * SR)
    t = np.arange(n) / SR
    return (np.sin(2 * np.pi * f * t) * np.exp(-t * 2.6) + .3 * np.sin(2 * np.pi * f * 4 * t) * np.exp(-t * 7)) * env(n, .002, .3)


def clack(pitch=1.):
    n = int(.07 * SR)
    t = np.arange(n) / SR
    return (np.sin(2 * np.pi * 1900 * pitch * t) * np.exp(-t * 90) + .5 * np.sin(2 * np.pi * 3100 * pitch * t) * np.exp(-t * 140) + .25 * rng.standard_normal(n) * np.exp(-t * 220)) * env(n, .0005, .01)


def thud():
    n = int(.25 * SR)
    t = np.arange(n) / SR
    return np.sin(2 * np.pi * (52 * t + 60 * (1 - np.exp(-t * 30)) / 30)) * np.exp(-t * 14) * env(n, .001, .05)


class Mix:
    def __init__(self, bpm, bars):
        self.beat = 60 / bpm
        self.n = int(round(bars * 4 * self.beat * SR))
        self.dry, self.wet = np.zeros((2, self.n)), np.zeros((2, self.n))

    def add(self, sound, beat, gain, pan=0., echo=.25):
        at = (int(round(beat * self.beat * SR)) + np.arange(len(sound))) % self.n
        for side, g in enumerate((np.cos((pan + 1) * np.pi / 4), np.sin((pan + 1) * np.pi / 4))):
            np.add.at(self.dry[side], at, sound * gain * g)
            np.add.at(self.wet[side], at, sound * gain * g * echo)

    def save(self, path, room=1.6, peak=.8):
        """With a stone room round it, and as an ogg."""
        n = int(room * 1.5 * SR)
        t = np.arange(n) / SR
        out = np.empty_like(self.dry)
        for s in (0, 1):
            ir = rng.standard_normal(n) * 10 ** (-3 * t / room) * np.clip(t / .012, 0, 1)
            spec = np.fft.rfft(ir)
            spec *= 1 / (1 + (np.fft.rfftfreq(n, 1 / SR) / 3200) ** 2)
            ir = np.fft.irfft(spec, n)
            ir /= np.sqrt((ir ** 2).sum())
            full = np.zeros(self.n)
            np.add.at(full, np.arange(n) % self.n, ir)
            out[s] = self.dry[s] + np.fft.irfft(np.fft.rfft(self.wet[s]) * np.fft.rfft(full), self.n)
        # Nothing below the bass, and the odd peak rounded off
        spec = np.fft.rfft(out, axis=1)
        f = np.fft.rfftfreq(self.n, 1 / SR)
        out = np.fft.irfft(spec * (f / 30) ** 2 / (1 + (f / 30) ** 2), self.n, axis=1)
        out = np.tanh(out / np.percentile(np.abs(out), 99.7) * .8)
        out *= peak / np.abs(out).max()
        pcm = (out.T * 32767).astype('<i2').tobytes()
        subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-f', 's16le', '-ar', str(SR), '-ac', '2', '-i', '-', '-c:a', 'libvorbis', '-q:a', '4', '-map_metadata', '-1', path], input=pcm, check=True)
        return out


# ---- the Anthem, a bar a row: bass, the choir's three parts, the tune on one, two and three
A = [
    ('D2', 'D4 F4 A4', 'D5 F5 A5'), ('G2', 'D4 G4 Bb4', 'Bb5 A5 G5'), ('A2', 'C#4 G4 A4', 'E5 G5 C#5'), ('D2', 'D4 F4 A4', 'D5 E5 F5'),
    ('Bb2', 'D4 F4 Bb4', 'D5 F5 Bb5'), ('G2', 'D4 G4 Bb4', 'A5 G5 D5'), ('E2', 'E4 G4 Bb4', 'E5 D5 Bb4'), ('A2', 'C#4 E4 A4', 'A4 B4 C#5'),
]
B = [
    ('F2', 'C4 F4 A4', 'A5 G5 F5'), ('C2', 'C4 E4 G4', 'G5 E5 C5'), ('G2', 'Bb3 D4 G4', 'Bb5 A5 G5'), ('D2', 'A3 D4 F4', 'F5 E5 D5'),
    ('Bb2', 'Bb3 D4 F4', 'F5 D5 Bb4'), ('G2', 'Bb3 D4 G4', 'G5 F5 D5'), ('A2', 'A3 D4 E4', 'E5 D5 E5'), ('A2', 'A3 C#4 G4', 'C#5 E5 G5'),
]
UP = lambda s, k: s[:-1] + str(int(s[-1]) + k)


def rooms():
    """Sneaking about: pizzicato, bones, a pulse lead that hands the tune to the choir and back."""
    m = Mix(112, 32)
    for i, (bass, parts, tune) in enumerate(A + B + A + B):
        at, part, verse = i * 4, i // 8, i % 8
        chord, notes = parts.split(), tune.split()
        full = part > 0
        m.add(pluck(hz(bass), .5), at, .42); m.add(pluck(hz(UP(chord[0], -1)), .4), at + 1, .3, -.1); m.add(pluck(hz(bass), .4), at + 2, .34)
        for k, x in enumerate(chord):
            for b in (.5, 1.5, 2.5):
                m.add(pluck(hz(x), .2), at + b, .1, .35 - k * .2)
        # bones: they get the off-beats, and never touch the fourth
        for b, p in ((0, 1.), (1, .8), (1.5, 1.2), (2, .9)) if full else ((0, 1.), (2, .9)):
            m.add(clack(p), at + b, .16, .4 if b % 1 else -.4)
        if full:
            m.add(thud(), at, .36); m.add(thud(), at + 2, .2)
        for b, x in enumerate(notes):
            if part in (0, 1, 3):
                m.add(bone(hz(x), 1), at + b, .3, .3)
            if part in (1, 3):
                m.add(pulse(hz(x), m.beat * .85), at + b, .16, -.25)
            if part == 2:
                m.add(choir(hz(x), m.beat * .9, 'ah'), at + b, .3, -.1, .5)
        # the tune's last note runs on in quavers where the page would turn
        if verse in (3, 7) and part in (1, 3):
            m.add(bone(hz(notes[1]), 1), at + 2.5, .2, .3)
        if full:
            for k, x in enumerate(chord):
                m.add(choir(hz(x), m.beat * 2.7, 'oo' if part < 3 else 'ah'), at, .17, (-.6, 0, .6)[k], .5)
    return m


def stage():
    """The choir in rows, the organ under it, and a timpani counting. No page after bar eight, so: again."""
    m = Mix(76, 16)
    for i, (bass, parts, tune) in enumerate(A + B):
        at, chord = i * 4, parts.split()
        m.add(organ(hz(bass), m.beat * 3), at, .16, 0, .5); m.add(organ(hz(UP(bass, 1)), m.beat * 3), at, .08, 0, .5)
        for b in (0, 1, 2):
            m.add(thud(), at + b, (.7, .35, .45)[b], 0, .5)
        for k, x in enumerate(chord):
            m.add(choir(hz(x), m.beat * 2.8, 'ah', 3), at, .24, (-.7, 0, .7)[k], .6)
            m.add(choir(hz(UP(x, -1)), m.beat * 2.8, 'oo', 2), at, .2, (.5, -.2, -.5)[k], .6)
        for b, x in enumerate(tune.split()):
            m.add(choir(hz(x), m.beat * .95, 'ah'), at + b, .36, .1, .6)
            m.add(clack(.7), at + b, .1, -.3, .7)
    return m


def rest():
    """A music box, and nobody singing: they are asleep, or gone. Bars seven and eight are the last page: home, and nothing."""
    m = Mix(66, 9)
    for i, (bass, parts, tune) in enumerate(A[:6] + [('A2', 'C#4 E4 G4', 'E5 D5 C#5'), ('D2', 'D4 F#4 A4', 'D5')]):
        at, chord = i * 4, parts.split()
        m.add(pluck(hz(bass), 1.5), at, .3, 0, .4)
        for k, x in enumerate(chord):
            m.add(musicbox(hz(UP(x, 1)), 1), at + .5 + k, .1, (.4, -.4, .2)[k], .5)
        for b, x in enumerate(tune.split()):
            m.add(musicbox(hz(UP(x, 1)), 1), at + b, .26, -.1, .5)
    return m


def wake():
    """The same notes with somebody else's hat on: D major, three in a bar with no rest, a piano with a felt missing and a box of bones."""
    m = Mix(168, 24); chords = [('D2', 'F#4 A4 D5'), ('A2', 'E4 G4 C#5'), ('D2', 'F#4 A4 D5'), ('G2', 'G4 B4 D5'), ('D2', 'F#4 A4 D5'), ('B2', 'F#4 B4 D5'), ('E2', 'E4 G#4 D5'), ('A2', 'E4 G4 C#5')]
    # (Bars of three: thirty-two of them are twenty-four of the mixer's)
    tunes = [['D5 F#5 A5', 'B5 A5 G5', 'F#5 . D5', 'B5 . G5', 'A5 F#5 D5', 'F#5 . B4', 'E5 D5 E5', 'C#5 . .'], ['D5 F#5 A5', 'D6 C#6 A5', 'B5 . F#5', 'G5 A5 B5', 'A5 . F#5', 'D5 E5 F#5', 'G#5 . E5', 'A5 . .'],
             ['. A5 A5', '. G5 E5', '. F#5 F#5', '. D5 B4', '. A5 D6', '. C#6 B5', 'G#5 A5 B5', 'A5 G5 E5'], ['D5 F#5 A5', 'B5 A5 G5', 'F#5 . D5', 'B5 . G5', 'A5 F#5 D5', 'B5 . G#5', 'A5 G5 C#5', 'D5 . .']]
    for v, tune in enumerate(tunes):
        for i, ((bass, parts), line) in enumerate(zip(chords, tune)):
            at = (v * 8 + i) * 3; chord = parts.split()
            if i == 7 and v == 3: bass, chord = 'D2', ['F#4', 'A4', 'D5']
            m.add(pluck(hz(bass), .7), at, .5, -.1); m.add(thud(), at, .22)
            for b in (1, 2):
                for k, x in enumerate(chord): m.add(pluck(hz(x), .18), at + b + .02 * k, .13, .3 - k * .2)
                m.add(clack((1., 1.3)[b - 1]), at + b, .1, .5)
            for b, x in enumerate(line.split()):
                if x == '.': continue
                late = (.06, -.03, .09, 0)[(i + b) % 4]                    # (Nobody's counting)
                m.add(pluck(hz(x), .5), at + b + late, .3, -.2); m.add(pluck(hz(x) * 1.006, .5), at + b + late, .16, -.2)
                if v in (1, 3): m.add(pulse(hz(x), m.beat * .9), at + b, .09, .3)
                if v == 2: m.add(bone(hz(UP(x, 1)), 1), at + b + .5, .16, .35)
            if v in (2, 3) and i % 2 == 0:
                for k, x in enumerate(chord): m.add(choir(hz(x), m.beat * 4.6, 'oo'), at, .12, (-.6, 0, .6)[k], .5)
    return m


if __name__ == '__main__':
    out = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'DarkWorld', 'Tunes')
    os.makedirs(out, exist_ok=True)
    for name, make, room, peak in (('BoneChoir', rooms, 1.1, .8), ('BoneChoirStage', stage, 2.6, .8), ('BoneChoirRest', rest, 2.2, .6), ('BoneChoirWake', wake, 1., .75)):
        # (All of them, or the ones that are named)
        if len(sys.argv) > 1 and name not in sys.argv[1:]:
            continue
        m = make()
        x = m.save(os.path.join(out, name + '.ogg'), room, peak)
        print(f'{name}: {m.n / SR:.2f} s, rms {20 * np.log10(np.sqrt((x ** 2).mean())):.1f} dB')
