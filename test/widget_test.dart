import 'package:flutter_test/flutter_test.dart';

import 'package:terlinet3dcity2/main.dart';

void main() {
  testWidgets('Shows the TerlineT text logo in the center', (
    WidgetTester tester,
  ) async {
    await tester.pumpWidget(const MyApp());
    await tester.pump(const Duration(milliseconds: 100));

    expect(find.text('T'), findsNWidgets(2));
    expect(find.text('E R L I N E'), findsOneWidget);
  });

  testWidgets('Play button opens the game screen', (WidgetTester tester) async {
    await tester.pumpWidget(const MyApp());

    expect(find.text('PLAY'), findsOneWidget);
    await tester.tap(find.text('PLAY'));
    await tester.pump();
    await tester.pump(const Duration(milliseconds: 300));
    expect(find.text('EM DESENVOLVIMENTO'), findsOneWidget);

    await tester.tap(find.text('VOLTAR'));
    await tester.pump();
    await tester.pump(const Duration(milliseconds: 300));
    expect(find.text('PLAY'), findsOneWidget);
  });
}
