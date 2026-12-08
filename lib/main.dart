import 'dart:async';
import 'dart:math' as math;
import 'dart:ui_web' as ui_web;

import 'package:audioplayers/audioplayers.dart';
import 'package:flutter/foundation.dart' show kIsWeb;
import 'package:flutter/material.dart';
import 'package:web/web.dart' as web;

void main() {
  if (kIsWeb) {
    ui_web.platformViewRegistry.registerViewFactory(
      'unity-webgl-view',
      (int viewId) {
        final iframe = web.HTMLIFrameElement()
          ..src = 'unity/index.html'
          ..style.border = 'none'
          ..style.width = '100%'
          ..style.height = '100%'
          ..style.filter = 'brightness(1.0) contrast(1.05)';
        return iframe;
      },
    );
  }
  runApp(const MyApp());
}

class MyApp extends StatelessWidget {
  const MyApp({super.key});

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      title: 'TerlineT',
      debugShowCheckedModeBanner: false,
      theme: ThemeData(
        brightness: Brightness.dark,
        // Fundo mais claro (era 0xFF050914)
        scaffoldBackgroundColor: const Color(0xFF0F1B33),
        colorScheme: ColorScheme.fromSeed(
          seedColor: Colors.blueAccent,
          brightness: Brightness.dark,
        ),
      ),
      home: const MyHomePage(),
    );
  }
}

class MyHomePage extends StatefulWidget {
  const MyHomePage({super.key});

  @override
  State<MyHomePage> createState() => _MyHomePageState();
}

class _MyHomePageState extends State<MyHomePage>
    with SingleTickerProviderStateMixin {
  late final AnimationController _controller;
  late final AudioPlayer _homeAudioPlayer;

  @override
  void initState() {
    super.initState();
    _homeAudioPlayer = AudioPlayer();
    unawaited(_startHomeMusic());
    _controller = AnimationController(
      vsync: this,
      duration: const Duration(seconds: 12),
    )..repeat();
  }

  @override
  void dispose() {
    _controller.dispose();
    unawaited(_disposeHomeAudioPlayer());
    super.dispose();
  }

  Future<void> _startHomeMusic() async {
    try {
      await _homeAudioPlayer.setReleaseMode(ReleaseMode.loop);
      await _homeAudioPlayer.play(AssetSource('audio/badabim.mp3'));
    } catch (error, stackTrace) {
      debugPrint('Could not play the home-screen music: $error');
      debugPrintStack(stackTrace: stackTrace);
    }
  }

  Future<void> _pauseHomeMusic() async {
    try {
      await _homeAudioPlayer.pause();
    } catch (error, stackTrace) {
      debugPrint('Could not pause the home-screen music: $error');
      debugPrintStack(stackTrace: stackTrace);
    }
  }

  Future<void> _resumeHomeMusic() async {
    try {
      await _homeAudioPlayer.resume();
    } catch (error, stackTrace) {
      debugPrint('Could not resume the home-screen music: $error');
      debugPrintStack(stackTrace: stackTrace);
    }
  }

  Future<void> _disposeHomeAudioPlayer() async {
    try {
      await _homeAudioPlayer.dispose();
    } catch (error, stackTrace) {
      debugPrint('Could not release the home-screen audio player: $error');
      debugPrintStack(stackTrace: stackTrace);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: Stack(
        fit: StackFit.expand,
        children: [
          const CustomPaint(painter: QuantumBackgroundPainter()),
          Center(
            child: AnimatedBuilder(
              animation: _controller,
              builder: (context, _) {
                final angle = _controller.value * 2 * math.pi;
                return SizedBox(
                  width: 360,
                  height: 360,
                  child: Stack(
                    alignment: Alignment.center,
                    clipBehavior: Clip.none,
                    children: [
                      Transform(
                        transform: Matrix4.identity()
                          ..setEntry(3, 2, 0.002)
                          ..rotateX(angle)
                          ..rotateY(angle * 1.5),
                        alignment: Alignment.center,
                        child: Transform.scale(scale: 2, child: _buildCube()),
                      ),
                      Column(
                        mainAxisSize: MainAxisSize.min,
                        children: [
                          Semantics(
                            label: 'Logo TerlineT',
                            child: Container(
                              padding: const EdgeInsets.symmetric(
                                horizontal: 12,
                                vertical: 10,
                              ),
                              decoration: BoxDecoration(
                                // Antes: scaffoldBackgroundColor com 0.88
                                color: const Color(0xE60F1B33),
                                borderRadius: BorderRadius.circular(16),
                                boxShadow: [
                                  BoxShadow(
                                    color: Colors.blueAccent.withValues(
                                      alpha: 0.28,
                                    ),
                                    blurRadius: 28,
                                    spreadRadius: 3,
                                  ),
                                ],
                              ),
                              child: const Row(
                                mainAxisSize: MainAxisSize.min,
                                crossAxisAlignment: CrossAxisAlignment.center,
                                children: [
                                  Text(
                                    'T',
                                    style: TextStyle(
                                      fontSize: 38,
                                      fontWeight: FontWeight.w100,
                                      shadows: [
                                        Shadow(
                                          color: Colors.cyanAccent,
                                          blurRadius: 8,
                                        ),
                                      ],
                                    ),
                                  ),
                                  SizedBox(width: 6),
                                  Text(
                                    'E R L I N E',
                                    style: TextStyle(
                                      fontSize: 13,
                                      fontWeight: FontWeight.w200,
                                      letterSpacing: 3.5,
                                      shadows: [
                                        Shadow(
                                          color: Colors.blueAccent,
                                          blurRadius: 6,
                                        ),
                                      ],
                                    ),
                                  ),
                                  SizedBox(width: 6),
                                  Text(
                                    'T',
                                    style: TextStyle(
                                      fontSize: 38,
                                      fontWeight: FontWeight.w100,
                                      shadows: [
                                        Shadow(
                                          color: Colors.cyanAccent,
                                          blurRadius: 8,
                                        ),
                                      ],
                                    ),
                                  ),
                                ],
                              ),
                            ),
                          ),
                          const SizedBox(height: 58),
                          SizedBox(
                            width: 148,
                            height: 46,
                            child: ElevatedButton.icon(
                              onPressed: _openGame,
                              icon: const Icon(
                                Icons.play_arrow_rounded,
                                size: 24,
                              ),
                              label: const Text('PLAY'),
                              style: ElevatedButton.styleFrom(
                                foregroundColor: Colors.cyanAccent,
                                // Antes: 0xE6081427
                                backgroundColor: const Color(0xE613254A),
                                shadowColor: Colors.cyanAccent.withValues(
                                  alpha: 0.75,
                                ),
                                elevation: 14,
                                side: const BorderSide(
                                  color: Colors.cyanAccent,
                                  width: 1.5,
                                ),
                                shape: BeveledRectangleBorder(
                                  borderRadius: BorderRadius.circular(8),
                                ),
                                textStyle: const TextStyle(
                                  fontSize: 13,
                                  fontWeight: FontWeight.w700,
                                  letterSpacing: 4,
                                ),
                              ),
                            ),
                          ),
                        ],
                      ),
                    ],
                  ),
                );
              },
            ),
          ),
        ],
      ),
    );
  }

  Future<void> _openGame() async {
    unawaited(_pauseHomeMusic());
    if (!mounted) return;

    await Navigator.of(
      context,
    ).push(MaterialPageRoute<void>(builder: (_) => const GameScreen()));

    if (mounted) {
      await _resumeHomeMusic();
    }
  }

  Widget _buildCube() {
    const faceSize = 80.0;
    const depth = 50.0;
    return Stack(
      alignment: Alignment.center,
      clipBehavior: Clip.none,
      children: [
        _cubeFace(faceSize, depth, Colors.blueAccent),
        _cubeFace(faceSize, -depth, Colors.blueAccent),
        Transform(
          transform: Matrix4.identity()
            ..rotateY(math.pi / 2)
            ..translateByDouble(0.0, 0.0, depth, 1.0),
          alignment: Alignment.center,
          child: _cubeFace(faceSize, 0, Colors.cyanAccent),
        ),
        Transform(
          transform: Matrix4.identity()
            ..rotateY(-math.pi / 2)
            ..translateByDouble(0.0, 0.0, depth, 1.0),
          alignment: Alignment.center,
          child: _cubeFace(faceSize, 0, Colors.cyanAccent),
        ),
        Transform(
          transform: Matrix4.identity()
            ..rotateX(math.pi / 2)
            ..translateByDouble(0.0, 0.0, depth, 1.0),
          alignment: Alignment.center,
          child: _cubeFace(faceSize, 0, Colors.blueAccent),
        ),
        Transform(
          transform: Matrix4.identity()
            ..rotateX(-math.pi / 2)
            ..translateByDouble(0.0, 0.0, depth, 1.0),
          alignment: Alignment.center,
          child: _cubeFace(faceSize, 0, Colors.blueAccent),
        ),
      ],
    );
  }

  Widget _cubeFace(double size, double z, Color color) {
    return Transform(
      transform: Matrix4.identity()..translateByDouble(0.0, 0.0, z, 1.0),
      alignment: Alignment.center,
      child: Container(
        width: size,
        height: size,
        decoration: BoxDecoration(
          color: color.withValues(alpha: 0.1),
          border: Border.all(color: color.withValues(alpha: 0.8), width: 2),
          boxShadow: [
            BoxShadow(
              color: color.withValues(alpha: 0.2),
              blurRadius: 10,
              spreadRadius: 1,
            ),
          ],
        ),
      ),
    );
  }
}

class GameScreen extends StatefulWidget {
  const GameScreen({super.key});

  @override
  State<GameScreen> createState() => _GameScreenState();
}

class _GameScreenState extends State<GameScreen> {
  bool _showCharacterInfo = false;

  final characters = const [
    {
      'name': 'MCUnity Cyber',
      'desc': 'Manequim Cibernético',
      'icon': Icons.smart_toy_rounded,
    },
    {
      'name': 'HumanM Citizen',
      'desc': 'Cidadão Humano da Cidade',
      'icon': Icons.person_rounded,
    },
    {
      'name': 'Cyber Neon Cyan',
      'desc': 'Humano com Traje Ciano Emissivo',
      'icon': Icons.bolt_rounded,
    },
    {
      'name': 'Cyber Neon Pink',
      'desc': 'Humano com Traje Rosa Emissivo',
      'icon': Icons.favorite_rounded,
    },
    {
      'name': 'Dyp Penguin',
      'desc': 'Pinguim Clássico Dyp',
      'icon': Icons.pets_rounded,
    },
    {
      'name': 'Nice Penguin',
      'desc': 'Pinguim Amigável',
      'icon': Icons.sentiment_satisfied_alt_rounded,
    },
    {
      'name': 'Bad Penguin',
      'desc': 'Pinguim de Combate',
      'icon': Icons.shield_rounded,
    },
  ];

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: Stack(
        fit: StackFit.expand,
        children: [
          if (kIsWeb && !_showCharacterInfo)
            const HtmlElementView(viewType: 'unity-webgl-view')
          else ...[
            const CustomPaint(painter: QuantumBackgroundPainter()),
            SafeArea(
              child: SingleChildScrollView(
                padding: const EdgeInsets.symmetric(
                  horizontal: 24,
                  vertical: 20,
                ),
                child: Column(
                  children: [
                    Row(
                      mainAxisAlignment: MainAxisAlignment.spaceBetween,
                      children: [
                        IconButton(
                          onPressed: () => Navigator.of(context).pop(),
                          icon: const Icon(
                            Icons.arrow_back_rounded,
                            color: Colors.cyanAccent,
                          ),
                          tooltip: 'Voltar ao Menu',
                        ),
                        const Text(
                          'TERLINET CITY 3D',
                          style: TextStyle(
                            color: Colors.cyanAccent,
                            fontSize: 22,
                            fontWeight: FontWeight.w300,
                            letterSpacing: 6,
                            shadows: [
                              Shadow(
                                color: Colors.cyanAccent,
                                blurRadius: 12,
                              ),
                            ],
                          ),
                        ),
                        IconButton(
                          onPressed: () {
                            setState(() {
                              _showCharacterInfo = !_showCharacterInfo;
                            });
                          },
                          icon: Icon(
                            _showCharacterInfo
                                ? Icons.videogame_asset_rounded
                                : Icons.info_outline_rounded,
                            color: Colors.cyanAccent,
                          ),
                          tooltip: _showCharacterInfo
                              ? 'Voltar ao Jogo WebGL'
                              : 'Ver Personagens & Controles',
                        ),
                      ],
                    ),
                    const SizedBox(height: 12),
                    const Text(
                      'VARIEDADE DE PERSONAGENS NO GAME',
                      style: TextStyle(
                        color: Colors.white70,
                        fontSize: 12,
                        letterSpacing: 3,
                      ),
                    ),
                    const SizedBox(height: 20),
                    Container(
                      constraints: const BoxConstraints(maxWidth: 680),
                      padding: const EdgeInsets.all(16),
                      decoration: BoxDecoration(
                        // Antes: 0xE6081427
                        color: const Color(0xE613254A),
                        borderRadius: BorderRadius.circular(16),
                        border: Border.all(
                          color: Colors.cyanAccent.withValues(alpha: 0.5),
                        ),
                        boxShadow: [
                          BoxShadow(
                            color: Colors.cyanAccent.withValues(alpha: 0.18),
                            blurRadius: 24,
                          ),
                        ],
                      ),
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          const Row(
                            children: [
                              Icon(
                                Icons.groups_rounded,
                                color: Colors.cyanAccent,
                                size: 22,
                              ),
                              SizedBox(width: 10),
                              Expanded(
                                child: Text(
                                  'PERSONAGENS DISPONÍVEIS (Pressione "C" ou toque em "CHAR")',
                                  style: TextStyle(
                                    color: Colors.cyanAccent,
                                    fontSize: 13,
                                    fontWeight: FontWeight.bold,
                                    letterSpacing: 1.2,
                                  ),
                                ),
                              ),
                            ],
                          ),
                          const SizedBox(height: 14),
                          Wrap(
                            spacing: 10,
                            runSpacing: 10,
                            children: characters.map((c) {
                              return Container(
                                width: 200,
                                padding: const EdgeInsets.all(12),
                                decoration: BoxDecoration(
                                  color: Colors.black38,
                                  borderRadius: BorderRadius.circular(12),
                                  border: Border.all(
                                    color: Colors.blueAccent.withValues(
                                      alpha: 0.4,
                                    ),
                                  ),
                                ),
                                child: Row(
                                  children: [
                                    Icon(
                                      c['icon'] as IconData,
                                      color: Colors.cyanAccent,
                                      size: 24,
                                    ),
                                    const SizedBox(width: 10),
                                    Expanded(
                                      child: Column(
                                        crossAxisAlignment:
                                            CrossAxisAlignment.start,
                                        children: [
                                          Text(
                                            c['name'] as String,
                                            style: const TextStyle(
                                              color: Colors.white,
                                              fontWeight: FontWeight.bold,
                                              fontSize: 13,
                                            ),
                                          ),
                                          const SizedBox(height: 2),
                                          Text(
                                            c['desc'] as String,
                                            style: const TextStyle(
                                              color: Colors.white60,
                                              fontSize: 10,
                                            ),
                                          ),
                                        ],
                                      ),
                                    ),
                                  ],
                                ),
                              );
                            }).toList(),
                          ),
                        ],
                      ),
                    ),
                    const SizedBox(height: 20),
                    Container(
                      constraints: const BoxConstraints(maxWidth: 680),
                      padding: const EdgeInsets.all(16),
                      decoration: BoxDecoration(
                        // Antes: 0xE6081427
                        color: const Color(0xE613254A),
                        borderRadius: BorderRadius.circular(16),
                        border: Border.all(
                          color: Colors.blueAccent.withValues(alpha: 0.5),
                        ),
                      ),
                      child: const Row(
                        mainAxisAlignment: MainAxisAlignment.spaceAround,
                        children: [
                          _ControlBadge(
                            icon: Icons.sports_esports_rounded,
                            label: 'WASD / Joystick',
                            action: 'Mover',
                          ),
                          _ControlBadge(
                            icon: Icons.swap_horiz_rounded,
                            label: 'C / CHAR',
                            action: 'Trocar Personagem',
                          ),
                          _ControlBadge(
                            icon: Icons.directions_car_rounded,
                            label: 'E / ENTER',
                            action: 'Entrar Veículo',
                          ),
                          _ControlBadge(
                            icon: Icons.space_bar_rounded,
                            label: 'SPACE / JUMP',
                            action: 'Pular',
                          ),
                        ],
                      ),
                    ),
                    const SizedBox(height: 24),
                    OutlinedButton.icon(
                      onPressed: () => Navigator.of(context).pop(),
                      icon: const Icon(Icons.arrow_back_rounded),
                      label: const Text('VOLTAR AO MENU'),
                      style: OutlinedButton.styleFrom(
                        foregroundColor: Colors.cyanAccent,
                        padding: const EdgeInsets.symmetric(
                          horizontal: 24,
                          vertical: 14,
                        ),
                        side: const BorderSide(color: Colors.cyanAccent),
                      ),
                    ),
                  ],
                ),
              ),
            ),
          ],
          if (kIsWeb)
            Positioned(
              top: 20,
              left: 20,
              child: SafeArea(
                child: CircleAvatar(
                  // Antes: 0xCC050914
                  backgroundColor: const Color(0xCC13254A),
                  child: IconButton(
                    icon: Icon(
                      _showCharacterInfo
                          ? Icons.videogame_asset_rounded
                          : Icons.arrow_back_rounded,
                      color: Colors.cyanAccent,
                    ),
                    onPressed: () {
                      if (_showCharacterInfo) {
                        setState(() {
                          _showCharacterInfo = false;
                        });
                      } else {
                        Navigator.of(context).pop();
                      }
                    },
                    tooltip: 'Voltar',
                  ),
                ),
              ),
            ),
        ],
      ),
    );
  }
}

class _ControlBadge extends StatelessWidget {
  final IconData icon;
  final String label;
  final String action;

  const _ControlBadge({
    required this.icon,
    required this.label,
    required this.action,
  });

  @override
  Widget build(BuildContext context) {
    return Column(
      children: [
        Icon(icon, color: Colors.cyanAccent, size: 20),
        const SizedBox(height: 4),
        Text(
          label,
          style: const TextStyle(
            color: Colors.white,
            fontWeight: FontWeight.bold,
            fontSize: 11,
          ),
        ),
        Text(
          action,
          style: const TextStyle(color: Colors.white60, fontSize: 10),
        ),
      ],
    );
  }
}

class QuantumBackgroundPainter extends CustomPainter {
  const QuantumBackgroundPainter();

  @override
  void paint(Canvas canvas, Size size) {
    final background = Paint()
      ..shader = const RadialGradient(
        // Antes: #0B1830 → #050914
        colors: [Color(0xFF1B2E52), Color(0xFF0F1B33)],
        radius: 1.1,
      ).createShader(Offset.zero & size);
    canvas.drawRect(Offset.zero & size, background);

    final diagonal = math.sqrt(
      size.width * size.width + size.height * size.height,
    );
    final textPainter = TextPainter(
      textDirection: TextDirection.ltr,
      text: const TextSpan(
        text: 'QUÂNTICA',
        style: TextStyle(
          fontSize: 54,
          fontWeight: FontWeight.w600,
          letterSpacing: 7,
          // Antes: 0x1A55DFFF (quase invisível)
          color: Color(0x3355DFFF),
          shadows: [Shadow(color: Color(0x223B82F6), blurRadius: 14)],
        ),
      ),
    )..layout();

    canvas.save();
    canvas.translate(size.width / 2, size.height / 2);
    canvas.rotate(-0.16);
    for (var row = -diagonal; row <= diagonal; row += 112) {
      final rowIndex = ((row + diagonal) / 112).round();
      final offsetX = rowIndex.isEven ? 0.0 : -textPainter.width / 2;
      for (
        var x = -diagonal + offsetX;
        x <= diagonal;
        x += textPainter.width + 54
      ) {
        textPainter.paint(canvas, Offset(x, row));
      }
    }
    canvas.restore();
  }

  @override
  bool shouldRepaint(covariant QuantumBackgroundPainter oldDelegate) => false;
}