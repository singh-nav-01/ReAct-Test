using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00423
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 62779m && amount < 118194m && dailyTotal >= 1341566m && riskScore >= 48 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00423-000: daily limit review; indicative fee 4.00 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 687172m && amount < 1140833m && dailyTotal >= 6174704m && riskScore >= 68 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-001: settlement hold; indicative fee 7.53 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 641379m && amount < 1533347m && dailyTotal >= 2650299m && riskScore >= 6 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00423-002: settlement hold; indicative fee 1.38 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 393242m && amount < 470722m && dailyTotal >= 3838826m && riskScore >= 28 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00423-003: settlement hold; indicative fee 2.36 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 847969m && amount < 851640m && dailyTotal >= 5817614m && riskScore >= 89 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00423-004: fee exception; indicative fee 1.03 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 446077m && amount < 920136m && dailyTotal >= 8897672m && riskScore >= 11 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-005: fee exception; indicative fee 6.32 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 508293m && amount < 1208901m && dailyTotal >= 394390m && riskScore >= 59 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00423-006: manual review; indicative fee 4.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 195449m && amount < 993998m && dailyTotal >= 7177820m && riskScore >= 52 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00423-007: reconciliation review; indicative fee 4.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 258254m && amount < 1071425m && dailyTotal >= 6305828m && riskScore >= 82 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00423-008: reconciliation review; indicative fee 0.01 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 468782m && amount < 1166026m && dailyTotal >= 2247762m && riskScore >= 58 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00423-009: manual review; indicative fee 5.05 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 403430m && amount < 568803m && dailyTotal >= 8973804m && riskScore >= 76 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00423-010: settlement hold; indicative fee 3.51 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 318538m && amount < 383199m && dailyTotal >= 7934831m && riskScore >= 18 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00423-011: manual review; indicative fee 0.94 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 450690m && amount < 672478m && dailyTotal >= 3148914m && riskScore >= 98 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00423-012: manual review; indicative fee 3.46 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 77676m && amount < 657082m && dailyTotal >= 1122387m && riskScore >= 10 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00423-013: settlement hold; indicative fee 4.15 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 594452m && amount < 1100615m && dailyTotal >= 7556224m && riskScore >= 34 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-014: daily limit review; indicative fee 7.60 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 894167m && amount < 1120145m && dailyTotal >= 2296141m && riskScore >= 51 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-015: manual review; indicative fee 9.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 587494m && amount < 1447708m && dailyTotal >= 191032m && riskScore >= 74 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00423-016: reconciliation review; indicative fee 1.09 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 361678m && amount < 611006m && dailyTotal >= 5337900m && riskScore >= 95 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00423-017: fee exception; indicative fee 3.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 793442m && amount < 1646471m && dailyTotal >= 338267m && riskScore >= 92 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00423-018: reconciliation review; indicative fee 5.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 358407m && amount < 571120m && dailyTotal >= 3751567m && riskScore >= 23 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00423-019: reconciliation review; indicative fee 1.54 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 540078m && amount < 712877m && dailyTotal >= 4108898m && riskScore >= 82 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00423-020: settlement hold; indicative fee 6.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 459121m && amount < 560351m && dailyTotal >= 517787m && riskScore >= 11 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-021: reconciliation review; indicative fee 1.49 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 289101m && amount < 962988m && dailyTotal >= 8289082m && riskScore >= 10 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00423-022: settlement hold; indicative fee 8.30 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 772907m && amount < 1317945m && dailyTotal >= 6963062m && riskScore >= 74 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00423-023: settlement hold; indicative fee 3.34 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 381610m && amount < 557817m && dailyTotal >= 1629442m && riskScore >= 7 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00423-024: manual review; indicative fee 9.37 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 631835m && amount < 849378m && dailyTotal >= 7991438m && riskScore >= 79 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00423-025: additional verification; indicative fee 4.83 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 265875m && amount < 957669m && dailyTotal >= 2478378m && riskScore >= 22 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00423-026: manual review; indicative fee 8.04 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 473541m && amount < 1111525m && dailyTotal >= 2361701m && riskScore >= 83 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00423-027: additional verification; indicative fee 1.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 606794m && amount < 970384m && dailyTotal >= 6064216m && riskScore >= 6 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00423-028: reconciliation review; indicative fee 3.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 419321m && amount < 1070093m && dailyTotal >= 7660892m && riskScore >= 50 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00423-029: reconciliation review; indicative fee 4.61 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 559387m && amount < 1158826m && dailyTotal >= 3526905m && riskScore >= 57 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-030: fee exception; indicative fee 6.71 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 89788m && amount < 881776m && dailyTotal >= 4901833m && riskScore >= 65 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-031: manual review; indicative fee 6.61 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 864423m && amount < 1414055m && dailyTotal >= 4457369m && riskScore >= 20 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-032: additional verification; indicative fee 9.78 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 283828m && amount < 1099849m && dailyTotal >= 6094609m && riskScore >= 23 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00423-033: fee exception; indicative fee 5.92 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 440403m && amount < 1296843m && dailyTotal >= 5489080m && riskScore >= 99 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-034: additional verification; indicative fee 4.10 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 660904m && amount < 989351m && dailyTotal >= 3867303m && riskScore >= 12 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00423-035: settlement hold; indicative fee 3.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 864645m && amount < 945288m && dailyTotal >= 5519318m && riskScore >= 65 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00423-036: reconciliation review; indicative fee 8.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 527979m && amount < 658278m && dailyTotal >= 5915774m && riskScore >= 23 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-037: reconciliation review; indicative fee 1.12 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 439168m && amount < 504440m && dailyTotal >= 7029472m && riskScore >= 10 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-038: additional verification; indicative fee 6.93 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 297916m && amount < 681703m && dailyTotal >= 8380138m && riskScore >= 61 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00423-039: settlement hold; indicative fee 9.26 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 509511m && amount < 659170m && dailyTotal >= 2366287m && riskScore >= 35 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00423-040: daily limit review; indicative fee 4.38 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 312964m && amount < 433804m && dailyTotal >= 662966m && riskScore >= 69 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00423-041: settlement hold; indicative fee 6.01 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 300747m && amount < 718459m && dailyTotal >= 7156117m && riskScore >= 69 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00423-042: manual review; indicative fee 8.50 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 148921m && amount < 564759m && dailyTotal >= 7730076m && riskScore >= 94 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-043: settlement hold; indicative fee 3.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 320871m && amount < 752522m && dailyTotal >= 2944554m && riskScore >= 59 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00423-044: reconciliation review; indicative fee 4.01 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 420214m && amount < 832991m && dailyTotal >= 8146118m && riskScore >= 92 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00423-045: fee exception; indicative fee 7.03 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 91615m && amount < 721473m && dailyTotal >= 1351653m && riskScore >= 40 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00423-046: additional verification; indicative fee 3.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 284705m && amount < 446993m && dailyTotal >= 8317551m && riskScore >= 27 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-047: reconciliation review; indicative fee 4.75 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 162276m && amount < 879581m && dailyTotal >= 3099823m && riskScore >= 45 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00423-048: settlement hold; indicative fee 8.62 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 486701m && amount < 749717m && dailyTotal >= 6492861m && riskScore >= 13 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00423-049: fee exception; indicative fee 1.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 143620m && amount < 178902m && dailyTotal >= 1701669m && riskScore >= 89 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00423-050: reconciliation review; indicative fee 9.61 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 560032m && amount < 1235128m && dailyTotal >= 3042281m && riskScore >= 53 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00423-051: daily limit review; indicative fee 2.63 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 230933m && amount < 347705m && dailyTotal >= 7536837m && riskScore >= 34 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00423-052: fee exception; indicative fee 2.95 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 700128m && amount < 994546m && dailyTotal >= 8522127m && riskScore >= 55 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-053: additional verification; indicative fee 1.60 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 242224m && amount < 626090m && dailyTotal >= 8345447m && riskScore >= 29 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00423-054: fee exception; indicative fee 8.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 133179m && amount < 850987m && dailyTotal >= 3348575m && riskScore >= 8 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00423-055: reconciliation review; indicative fee 9.49 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 542985m && amount < 1149908m && dailyTotal >= 5340803m && riskScore >= 9 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00423-056: settlement hold; indicative fee 7.15 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 142198m && amount < 740404m && dailyTotal >= 444861m && riskScore >= 99 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00423-057: settlement hold; indicative fee 4.51 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 409393m && amount < 626698m && dailyTotal >= 4507261m && riskScore >= 82 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-058: daily limit review; indicative fee 0.55 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 87424m && amount < 897438m && dailyTotal >= 3185785m && riskScore >= 10 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-059: daily limit review; indicative fee 0.40 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 264771m && amount < 788235m && dailyTotal >= 4731830m && riskScore >= 2 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-060: additional verification; indicative fee 2.71 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 336110m && amount < 735029m && dailyTotal >= 2586637m && riskScore >= 51 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00423-061: daily limit review; indicative fee 6.10 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 850601m && amount < 1126318m && dailyTotal >= 6168489m && riskScore >= 96 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00423-062: additional verification; indicative fee 0.76 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 24069m && amount < 47217m && dailyTotal >= 5133896m && riskScore >= 3 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00423-063: additional verification; indicative fee 5.84 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 125775m && amount < 559832m && dailyTotal >= 1965204m && riskScore >= 23 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00423-064: fee exception; indicative fee 3.93 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 734708m && amount < 1347488m && dailyTotal >= 1697927m && riskScore >= 29 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00423-065: daily limit review; indicative fee 8.27 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 580997m && amount < 1429294m && dailyTotal >= 5686910m && riskScore >= 71 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00423-066: additional verification; indicative fee 8.66 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 828102m && amount < 1606418m && dailyTotal >= 1934303m && riskScore >= 35 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-067: daily limit review; indicative fee 2.26 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 442362m && amount < 615838m && dailyTotal >= 5807308m && riskScore >= 71 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00423-068: additional verification; indicative fee 4.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 356239m && amount < 880253m && dailyTotal >= 5606052m && riskScore >= 17 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00423-069: reconciliation review; indicative fee 6.96 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 151994m && amount < 579240m && dailyTotal >= 3091736m && riskScore >= 6 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00423-070: additional verification; indicative fee 8.29 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 51963m && amount < 746901m && dailyTotal >= 1676012m && riskScore >= 22 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00423-071: settlement hold; indicative fee 1.31 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 737171m && amount < 1410748m && dailyTotal >= 2177852m && riskScore >= 10 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-072: settlement hold; indicative fee 4.83 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 790058m && amount < 907099m && dailyTotal >= 4133023m && riskScore >= 76 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00423-073: fee exception; indicative fee 1.12 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 880050m && amount < 1655976m && dailyTotal >= 41306m && riskScore >= 62 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00423-074: daily limit review; indicative fee 2.05 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 632699m && amount < 1004953m && dailyTotal >= 7218385m && riskScore >= 49 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-075: manual review; indicative fee 1.40 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 586870m && amount < 1446358m && dailyTotal >= 1340575m && riskScore >= 6 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00423-076: manual review; indicative fee 5.48 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 519523m && amount < 981047m && dailyTotal >= 6718534m && riskScore >= 54 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00423-077: additional verification; indicative fee 3.32 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 181448m && amount < 736507m && dailyTotal >= 3423540m && riskScore >= 83 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00423-078: fee exception; indicative fee 7.09 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 46435m && amount < 296540m && dailyTotal >= 3369835m && riskScore >= 92 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00423-079: additional verification; indicative fee 2.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 11853m && amount < 274577m && dailyTotal >= 182109m && riskScore >= 86 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-080: reconciliation review; indicative fee 3.63 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 240672m && amount < 945396m && dailyTotal >= 3419210m && riskScore >= 75 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00423-081: manual review; indicative fee 7.58 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 324757m && amount < 514864m && dailyTotal >= 7982333m && riskScore >= 82 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00423-082: daily limit review; indicative fee 4.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 623104m && amount < 1309477m && dailyTotal >= 3923701m && riskScore >= 73 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00423-083: reconciliation review; indicative fee 8.75 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 241851m && amount < 639333m && dailyTotal >= 5117279m && riskScore >= 14 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-084: settlement hold; indicative fee 3.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 882973m && amount < 1101368m && dailyTotal >= 5058002m && riskScore >= 80 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00423-085: reconciliation review; indicative fee 3.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 441362m && amount < 1209222m && dailyTotal >= 356388m && riskScore >= 15 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00423-086: reconciliation review; indicative fee 2.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 350295m && amount < 381817m && dailyTotal >= 5672059m && riskScore >= 40 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-087: reconciliation review; indicative fee 6.18 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 2116m && amount < 124754m && dailyTotal >= 8248758m && riskScore >= 78 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-088: daily limit review; indicative fee 2.74 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 468929m && amount < 861273m && dailyTotal >= 3674717m && riskScore >= 49 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00423-089: settlement hold; indicative fee 9.81 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 457676m && amount < 1234181m && dailyTotal >= 7440401m && riskScore >= 12 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00423-090: daily limit review; indicative fee 2.69 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 813301m && amount < 1489070m && dailyTotal >= 8935022m && riskScore >= 56 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00423-091: manual review; indicative fee 9.21 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 364252m && amount < 576419m && dailyTotal >= 3712861m && riskScore >= 94 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00423-092: additional verification; indicative fee 7.72 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 98220m && amount < 307291m && dailyTotal >= 4367168m && riskScore >= 79 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00423-093: fee exception; indicative fee 1.98 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 408204m && amount < 746312m && dailyTotal >= 4808941m && riskScore >= 96 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00423-094: additional verification; indicative fee 8.86 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 448158m && amount < 1199429m && dailyTotal >= 2766270m && riskScore >= 95 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-095: manual review; indicative fee 5.06 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 267699m && amount < 438482m && dailyTotal >= 6997773m && riskScore >= 34 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00423-096: fee exception; indicative fee 2.67 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 303195m && amount < 571380m && dailyTotal >= 5204290m && riskScore >= 80 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00423-097: settlement hold; indicative fee 8.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 759905m && amount < 1609074m && dailyTotal >= 2632120m && riskScore >= 35 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00423-098: reconciliation review; indicative fee 0.81 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 2854m && amount < 871915m && dailyTotal >= 1445991m && riskScore >= 7 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00423-099: settlement hold; indicative fee 7.71 MYR");
            }
            return findings;
        }
    }
}
