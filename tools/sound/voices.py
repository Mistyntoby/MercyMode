#!/usr/bin/env python3
"""Makes the characters' talking blips.

  voices.py render                    the soundfont ones, into DarkWorld/Voices/*.wav (these ship)
  voices.py gains <xnb folder>        the Gain numbers for the ones cut from Terraria's sounds (DarkVoices.cs; nothing's written)

Needs numpy, scipy, fluidsynth and FluidR3_GM.sf2 (Debian: fluidsynth fluid-soundfont-gm).
Every blip ends up equally loud to the ear (A-weighted), so nobody shouts because of their instrument.
"""
import re, struct, subprocess, sys, tempfile
from pathlib import Path
import numpy as np
from scipy.io import wavfile

SR = 44100
LOUD = 0.05
OUT = Path(__file__).resolve().parents[2] / 'DarkWorld' / 'Voices'
SF2 = '/usr/share/sounds/sf2/FluidR3_GM.sf2'

# file: (General MIDI program from 0, key, start ms, length ms, lowpass Hz)
NOTES = {
    'Bassoon': (70, 50, 25, 75, 4000),
    'Ocarina': (79, 65, 30, 75, 4000),
    'Harpsichord': (6, 65, 0, 75, 5000),
    'Woodblock': (115, 60, 0, 60, 5000),
    'Sax': (67, 46, 25, 75, 3500),
    'Bottle': (76, 67, 30, 80, 4000),
    'Kalimba': (108, 76, 0, 70, 6000),
    'Trombone': (57, 43, 30, 85, 3000),
    'Recorder': (74, 81, 25, 55, 6000),
    'MutedTrumpet': (59, 60, 25, 85, 4000),
    'Horn': (60, 48, 35, 90, 3000),
    'MusicBox': (10, 76, 0, 90, 7000),
    'Piano': (3, 57, 0, 80, 5000),
    'Oohs': (53, 77, 70, 90, 5000),
    'Pizzicato': (45, 69, 0, 75, 5000),
    'Choir': (52, 43, 90, 95, 4000),
    'Bass': (32, 48, 0, 90, 3000),
}


def note(program, key):
    events = (b'\0' + bytes([0xC0, program]) + b'\0' + bytes([0xB0, 91, 0]) + b'\0' + bytes([0xB0, 93, 0])
              + b'\x30' + bytes([0x90, key, 110]) + b'\x83\x00' + bytes([0x80, key, 0]) + b'\x83\x60\xff\x2f\0')
    midi = b'MThd' + struct.pack('>IHHH', 6, 0, 1, 480) + b'MTrk' + struct.pack('>I', len(events)) + events
    with tempfile.TemporaryDirectory() as d:
        Path(d, 'a.mid').write_bytes(midi)
        subprocess.run(['fluidsynth', '-niq', '-R', '0', '-C', '0', '-g', '0.8', '-r', str(SR), '-F', f'{d}/a.wav', SF2, f'{d}/a.mid'],
                       check=True, capture_output=True)
        a = wavfile.read(f'{d}/a.wav')[1].astype(float).mean(1) / 32768
    return a[np.argmax(abs(a) > 0.05 * abs(a).max()):]


def loudness(a):
    n = max(len(a), 4096)
    power = abs(np.fft.rfft(a, n)) ** 2
    f = np.fft.rfftfreq(n, 1 / SR) + 1e-9
    weight = (12194**2 * f**4) / ((f**2 + 20.6**2) * np.sqrt((f**2 + 107.7**2) * (f**2 + 737.9**2)) * (f**2 + 12194**2))
    return np.sqrt((power * weight**2).sum() / len(a) / n * 2)


def shape(a, start, ms, speed, low):
    """The same steps as Blip.Shape, before the gain."""
    a = a[start * SR // 1000:]
    at = np.arange(ms * SR // 1000) * speed
    at = at[at < len(a) - 1]
    b = np.interp(at, np.arange(len(a)), a)
    keep = 1 - np.exp(-2 * np.pi * low / SR)
    for _ in range(2):
        y = 0.0
        for i, v in enumerate(b):
            y += keep * (v - y)
            b[i] = y
    t = np.arange(len(b)) / SR * 1000
    return (b - b.mean()) * np.minimum(1, t / 2) * np.minimum(1, (t[-1] - t) / 12)


def xnb(path):
    b = Path(path).read_bytes()
    i = b.index(b'SoundEffectReader') + len('SoundEffectReader') + 6
    size, _, channels, rate, _, _, bits = struct.unpack('<IHHIIHH', b[i:i + 20])
    i += 4 + size
    data = b[i + 4:i + 4 + struct.unpack('<I', b[i:i + 4])[0]]
    a = np.frombuffer(data, '<i2') / 32768 if bits == 16 else (np.frombuffer(data, 'u1') - 128.0) / 128
    a = a[:len(a) // channels * channels].reshape(-1, channels).mean(1)
    return a if rate == SR else np.interp(np.arange(int((len(a) - 1) * SR / rate)) * rate / SR, np.arange(len(a)), a)


def main():
    if sys.argv[1:] == ['render']:
        for name, (program, key, start, ms, low) in NOTES.items():
            a = shape(note(program, key), start, ms, 1, low)
            a *= LOUD / loudness(a)
            assert abs(a).max() < 1, name
            wavfile.write(OUT / f'{name}.wav', SR, (a * 32767).astype('<i2'))
            print(f'{name:14s} peak {abs(a).max():.2f}')
    elif len(sys.argv) == 3 and sys.argv[1] == 'gains':
        source = (OUT / 'DarkVoices.cs').read_text(encoding='utf-8-sig')
        for s, start, ms, speed, low in re.findall(r'Blip\("(\w+)", (\d+), (\d+), ([\d.]+)f, ([\d.]+)f', source):
            a = shape(xnb(Path(sys.argv[2], s + '.xnb')), int(start), int(ms), float(speed), float(low))
            gain = LOUD / loudness(a)
            print(f'{s:14s} Gain {gain:.2f}f  peak {abs(a).max() * gain:.2f}')
    else:
        sys.exit(__doc__)


main()
