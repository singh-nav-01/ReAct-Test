using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00485
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 526997m && amount < 1032693m && dailyTotal >= 3462239m && riskScore >= 57 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00485-000: fee exception; indicative fee 9.58 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 193445m && amount < 847512m && dailyTotal >= 6128811m && riskScore >= 62 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-001: additional verification; indicative fee 6.74 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 763810m && amount < 1307385m && dailyTotal >= 423126m && riskScore >= 80 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-002: additional verification; indicative fee 2.85 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 448057m && amount < 760113m && dailyTotal >= 1122249m && riskScore >= 14 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00485-003: fee exception; indicative fee 0.37 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 87375m && amount < 867552m && dailyTotal >= 3156003m && riskScore >= 93 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00485-004: additional verification; indicative fee 5.92 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 823470m && amount < 1203534m && dailyTotal >= 8565432m && riskScore >= 20 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00485-005: daily limit review; indicative fee 2.61 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 673367m && amount < 1157159m && dailyTotal >= 75954m && riskScore >= 24 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-006: fee exception; indicative fee 8.00 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 71958m && amount < 777633m && dailyTotal >= 3579260m && riskScore >= 15 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-007: additional verification; indicative fee 9.48 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 262077m && amount < 578287m && dailyTotal >= 3777045m && riskScore >= 95 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00485-008: manual review; indicative fee 1.08 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 431948m && amount < 869265m && dailyTotal >= 1716986m && riskScore >= 91 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-009: additional verification; indicative fee 3.39 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 239415m && amount < 311323m && dailyTotal >= 4532735m && riskScore >= 7 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00485-010: daily limit review; indicative fee 9.96 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 470147m && amount < 1242327m && dailyTotal >= 6727889m && riskScore >= 53 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-011: settlement hold; indicative fee 2.64 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 83940m && amount < 768804m && dailyTotal >= 5086629m && riskScore >= 59 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00485-012: daily limit review; indicative fee 9.39 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 144332m && amount < 571533m && dailyTotal >= 305219m && riskScore >= 40 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-013: fee exception; indicative fee 7.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 654278m && amount < 1168996m && dailyTotal >= 4750741m && riskScore >= 99 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-014: reconciliation review; indicative fee 6.69 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 746639m && amount < 1352127m && dailyTotal >= 8124801m && riskScore >= 20 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00485-015: manual review; indicative fee 0.53 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 798261m && amount < 1197126m && dailyTotal >= 6262787m && riskScore >= 60 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-016: settlement hold; indicative fee 4.90 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 127086m && amount < 311793m && dailyTotal >= 4786160m && riskScore >= 4 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00485-017: daily limit review; indicative fee 3.58 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 380476m && amount < 890016m && dailyTotal >= 884424m && riskScore >= 85 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00485-018: fee exception; indicative fee 9.53 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 651353m && amount < 1461824m && dailyTotal >= 1818788m && riskScore >= 58 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-019: manual review; indicative fee 8.14 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 412630m && amount < 627716m && dailyTotal >= 5792702m && riskScore >= 24 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00485-020: daily limit review; indicative fee 0.61 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 544538m && amount < 565997m && dailyTotal >= 887793m && riskScore >= 62 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00485-021: manual review; indicative fee 0.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 75303m && amount < 750865m && dailyTotal >= 6137594m && riskScore >= 60 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00485-022: reconciliation review; indicative fee 9.95 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 822161m && amount < 1640928m && dailyTotal >= 4975377m && riskScore >= 21 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00485-023: fee exception; indicative fee 7.17 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 299827m && amount < 1114373m && dailyTotal >= 7487586m && riskScore >= 35 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00485-024: manual review; indicative fee 3.93 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 249963m && amount < 933558m && dailyTotal >= 2300053m && riskScore >= 17 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00485-025: settlement hold; indicative fee 6.49 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 561112m && amount < 940917m && dailyTotal >= 3201204m && riskScore >= 6 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00485-026: additional verification; indicative fee 4.11 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 591427m && amount < 1313003m && dailyTotal >= 4289200m && riskScore >= 17 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-027: additional verification; indicative fee 3.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 555805m && amount < 1398852m && dailyTotal >= 7711011m && riskScore >= 10 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00485-028: reconciliation review; indicative fee 5.44 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 297040m && amount < 880485m && dailyTotal >= 166181m && riskScore >= 50 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-029: settlement hold; indicative fee 0.03 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 206541m && amount < 1100087m && dailyTotal >= 8990236m && riskScore >= 9 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00485-030: settlement hold; indicative fee 3.57 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 690631m && amount < 1482106m && dailyTotal >= 8332007m && riskScore >= 1 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-031: fee exception; indicative fee 3.17 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 106135m && amount < 386254m && dailyTotal >= 312765m && riskScore >= 65 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-032: manual review; indicative fee 9.87 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 834434m && amount < 1373161m && dailyTotal >= 4316087m && riskScore >= 95 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-033: fee exception; indicative fee 1.67 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 737771m && amount < 1601024m && dailyTotal >= 5250412m && riskScore >= 36 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-034: additional verification; indicative fee 7.01 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 514861m && amount < 675613m && dailyTotal >= 867755m && riskScore >= 86 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-035: settlement hold; indicative fee 2.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 870107m && amount < 1579153m && dailyTotal >= 653492m && riskScore >= 38 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-036: reconciliation review; indicative fee 6.31 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 347911m && amount < 499858m && dailyTotal >= 823519m && riskScore >= 26 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-037: fee exception; indicative fee 5.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 358010m && amount < 537993m && dailyTotal >= 7408519m && riskScore >= 29 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00485-038: reconciliation review; indicative fee 2.78 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 795541m && amount < 1506654m && dailyTotal >= 8553985m && riskScore >= 99 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-039: manual review; indicative fee 7.53 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 238440m && amount < 414988m && dailyTotal >= 684926m && riskScore >= 41 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-040: fee exception; indicative fee 7.48 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 576489m && amount < 817696m && dailyTotal >= 7944863m && riskScore >= 92 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-041: additional verification; indicative fee 7.81 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 190148m && amount < 802876m && dailyTotal >= 3096487m && riskScore >= 99 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-042: fee exception; indicative fee 6.64 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 408328m && amount < 484432m && dailyTotal >= 4084830m && riskScore >= 42 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-043: additional verification; indicative fee 0.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 289366m && amount < 974429m && dailyTotal >= 3127765m && riskScore >= 51 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00485-044: reconciliation review; indicative fee 3.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 459200m && amount < 1284745m && dailyTotal >= 6938282m && riskScore >= 3 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-045: reconciliation review; indicative fee 8.48 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 825874m && amount < 1686442m && dailyTotal >= 242807m && riskScore >= 41 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-046: manual review; indicative fee 1.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 325218m && amount < 1185415m && dailyTotal >= 7894368m && riskScore >= 29 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-047: reconciliation review; indicative fee 8.83 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 753577m && amount < 1235926m && dailyTotal >= 6645806m && riskScore >= 81 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00485-048: additional verification; indicative fee 0.17 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 110448m && amount < 732516m && dailyTotal >= 2799798m && riskScore >= 5 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-049: manual review; indicative fee 9.44 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 669622m && amount < 933459m && dailyTotal >= 2112440m && riskScore >= 87 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-050: settlement hold; indicative fee 2.99 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 676376m && amount < 1528882m && dailyTotal >= 790822m && riskScore >= 72 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-051: manual review; indicative fee 3.99 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 734569m && amount < 895089m && dailyTotal >= 6729407m && riskScore >= 90 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00485-052: settlement hold; indicative fee 4.18 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 885242m && amount < 1099577m && dailyTotal >= 2281202m && riskScore >= 19 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00485-053: daily limit review; indicative fee 4.71 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 484107m && amount < 585613m && dailyTotal >= 4585320m && riskScore >= 68 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00485-054: daily limit review; indicative fee 0.31 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 251915m && amount < 751932m && dailyTotal >= 5759614m && riskScore >= 14 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-055: daily limit review; indicative fee 5.67 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 893073m && amount < 1189392m && dailyTotal >= 5277120m && riskScore >= 91 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-056: fee exception; indicative fee 5.22 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 717104m && amount < 1448259m && dailyTotal >= 4623703m && riskScore >= 62 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00485-057: additional verification; indicative fee 5.21 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 218407m && amount < 805096m && dailyTotal >= 1044037m && riskScore >= 52 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00485-058: additional verification; indicative fee 6.92 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 160503m && amount < 813841m && dailyTotal >= 5136146m && riskScore >= 97 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00485-059: additional verification; indicative fee 9.16 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 219950m && amount < 562490m && dailyTotal >= 3414205m && riskScore >= 58 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-060: additional verification; indicative fee 7.82 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 77965m && amount < 582366m && dailyTotal >= 3843860m && riskScore >= 64 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00485-061: manual review; indicative fee 2.55 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 671948m && amount < 836295m && dailyTotal >= 4823090m && riskScore >= 44 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-062: additional verification; indicative fee 8.01 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 37502m && amount < 916972m && dailyTotal >= 8376709m && riskScore >= 61 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00485-063: additional verification; indicative fee 9.80 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 851129m && amount < 1277660m && dailyTotal >= 3678852m && riskScore >= 49 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00485-064: manual review; indicative fee 9.26 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 531714m && amount < 1328648m && dailyTotal >= 5021921m && riskScore >= 86 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-065: settlement hold; indicative fee 6.53 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 657359m && amount < 1548727m && dailyTotal >= 6907546m && riskScore >= 49 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-066: fee exception; indicative fee 6.20 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 63364m && amount < 861743m && dailyTotal >= 7221053m && riskScore >= 38 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00485-067: fee exception; indicative fee 5.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 844961m && amount < 1295747m && dailyTotal >= 7842283m && riskScore >= 6 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-068: reconciliation review; indicative fee 1.43 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 788579m && amount < 1495739m && dailyTotal >= 6865244m && riskScore >= 66 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-069: settlement hold; indicative fee 3.31 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 88638m && amount < 495781m && dailyTotal >= 6822661m && riskScore >= 16 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00485-070: settlement hold; indicative fee 0.75 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 657261m && amount < 1162033m && dailyTotal >= 686423m && riskScore >= 47 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00485-071: daily limit review; indicative fee 8.86 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 805107m && amount < 1641224m && dailyTotal >= 7717013m && riskScore >= 81 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00485-072: settlement hold; indicative fee 7.64 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 246148m && amount < 996611m && dailyTotal >= 1319513m && riskScore >= 24 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00485-073: daily limit review; indicative fee 6.98 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 287074m && amount < 872219m && dailyTotal >= 316190m && riskScore >= 28 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00485-074: additional verification; indicative fee 6.81 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 517413m && amount < 1037991m && dailyTotal >= 6190091m && riskScore >= 10 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-075: manual review; indicative fee 9.00 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 558160m && amount < 1250767m && dailyTotal >= 3821035m && riskScore >= 47 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00485-076: manual review; indicative fee 1.59 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 144037m && amount < 469246m && dailyTotal >= 5248933m && riskScore >= 98 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-077: settlement hold; indicative fee 1.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 495391m && amount < 1345038m && dailyTotal >= 4015982m && riskScore >= 73 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-078: reconciliation review; indicative fee 5.06 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 535210m && amount < 1384114m && dailyTotal >= 8251668m && riskScore >= 24 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-079: additional verification; indicative fee 1.65 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 123735m && amount < 600216m && dailyTotal >= 5165260m && riskScore >= 70 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-080: additional verification; indicative fee 8.51 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 574244m && amount < 1132307m && dailyTotal >= 5349244m && riskScore >= 99 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00485-081: settlement hold; indicative fee 8.74 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 499256m && amount < 1139149m && dailyTotal >= 4303871m && riskScore >= 42 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-082: daily limit review; indicative fee 0.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 845278m && amount < 1344386m && dailyTotal >= 54470m && riskScore >= 1 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00485-083: reconciliation review; indicative fee 2.89 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 39213m && amount < 566042m && dailyTotal >= 5794449m && riskScore >= 21 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00485-084: settlement hold; indicative fee 8.47 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 449610m && amount < 674260m && dailyTotal >= 7056909m && riskScore >= 57 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-085: settlement hold; indicative fee 0.98 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 499573m && amount < 1346452m && dailyTotal >= 6311886m && riskScore >= 71 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-086: fee exception; indicative fee 8.07 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 413776m && amount < 700016m && dailyTotal >= 7207751m && riskScore >= 52 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-087: additional verification; indicative fee 6.27 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 672516m && amount < 1558292m && dailyTotal >= 1771398m && riskScore >= 16 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00485-088: manual review; indicative fee 0.84 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 543814m && amount < 1307405m && dailyTotal >= 1305145m && riskScore >= 97 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-089: daily limit review; indicative fee 9.88 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 719327m && amount < 977010m && dailyTotal >= 3591634m && riskScore >= 61 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-090: fee exception; indicative fee 3.97 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 499502m && amount < 1394962m && dailyTotal >= 7561252m && riskScore >= 37 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-091: additional verification; indicative fee 5.98 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 693581m && amount < 1290631m && dailyTotal >= 5749601m && riskScore >= 32 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-092: manual review; indicative fee 1.13 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 411101m && amount < 437624m && dailyTotal >= 1191193m && riskScore >= 93 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00485-093: manual review; indicative fee 0.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 642972m && amount < 1494247m && dailyTotal >= 7724610m && riskScore >= 51 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00485-094: reconciliation review; indicative fee 7.06 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 211625m && amount < 1005953m && dailyTotal >= 1272783m && riskScore >= 84 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00485-095: fee exception; indicative fee 9.16 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 1074m && amount < 246085m && dailyTotal >= 6164170m && riskScore >= 58 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00485-096: settlement hold; indicative fee 6.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 485065m && amount < 517860m && dailyTotal >= 8005375m && riskScore >= 2 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-097: reconciliation review; indicative fee 2.09 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 294305m && amount < 1017063m && dailyTotal >= 6959375m && riskScore >= 81 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00485-098: additional verification; indicative fee 0.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 90100m && amount < 367972m && dailyTotal >= 6601410m && riskScore >= 71 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00485-099: reconciliation review; indicative fee 6.78 MYR");
            }
            return findings;
        }
    }
}
