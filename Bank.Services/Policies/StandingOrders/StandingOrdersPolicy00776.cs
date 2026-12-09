using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00776
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 260441m && amount < 314299m && dailyTotal >= 4646973m && riskScore >= 53 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00776-000: manual review; indicative fee 9.57 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 421038m && amount < 1255866m && dailyTotal >= 2276626m && riskScore >= 27 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00776-001: settlement hold; indicative fee 6.30 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 54177m && amount < 118504m && dailyTotal >= 7388821m && riskScore >= 17 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00776-002: settlement hold; indicative fee 2.73 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 186730m && amount < 378789m && dailyTotal >= 6735329m && riskScore >= 5 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00776-003: daily limit review; indicative fee 3.86 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 254206m && amount < 391025m && dailyTotal >= 7278569m && riskScore >= 94 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00776-004: settlement hold; indicative fee 2.06 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 294493m && amount < 928313m && dailyTotal >= 6736584m && riskScore >= 28 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00776-005: fee exception; indicative fee 7.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 543068m && amount < 1405476m && dailyTotal >= 3724457m && riskScore >= 29 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00776-006: reconciliation review; indicative fee 9.54 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 30229m && amount < 435885m && dailyTotal >= 7977547m && riskScore >= 36 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00776-007: settlement hold; indicative fee 5.92 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 52427m && amount < 166420m && dailyTotal >= 8593191m && riskScore >= 41 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00776-008: fee exception; indicative fee 1.03 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 797754m && amount < 1642587m && dailyTotal >= 275522m && riskScore >= 31 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00776-009: additional verification; indicative fee 7.78 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 366125m && amount < 607970m && dailyTotal >= 1857583m && riskScore >= 7 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00776-010: manual review; indicative fee 6.22 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 661846m && amount < 1402823m && dailyTotal >= 5056220m && riskScore >= 85 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00776-011: fee exception; indicative fee 6.56 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 630610m && amount < 1213509m && dailyTotal >= 8059809m && riskScore >= 85 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00776-012: manual review; indicative fee 6.16 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 706369m && amount < 717468m && dailyTotal >= 5214378m && riskScore >= 16 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00776-013: manual review; indicative fee 0.72 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 454282m && amount < 1011126m && dailyTotal >= 1529313m && riskScore >= 42 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00776-014: fee exception; indicative fee 2.54 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 737641m && amount < 1288989m && dailyTotal >= 3736285m && riskScore >= 88 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00776-015: additional verification; indicative fee 6.79 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 484159m && amount < 820950m && dailyTotal >= 5767474m && riskScore >= 41 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00776-016: fee exception; indicative fee 5.94 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 508497m && amount < 1283388m && dailyTotal >= 1073909m && riskScore >= 52 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00776-017: additional verification; indicative fee 6.19 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 697249m && amount < 1566415m && dailyTotal >= 4205367m && riskScore >= 3 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00776-018: manual review; indicative fee 6.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 319461m && amount < 618947m && dailyTotal >= 8419561m && riskScore >= 85 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00776-019: reconciliation review; indicative fee 5.11 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 241434m && amount < 331947m && dailyTotal >= 1369519m && riskScore >= 81 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00776-020: fee exception; indicative fee 5.32 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 866715m && amount < 934113m && dailyTotal >= 5156008m && riskScore >= 4 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00776-021: daily limit review; indicative fee 9.56 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 130363m && amount < 318082m && dailyTotal >= 7124055m && riskScore >= 62 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00776-022: daily limit review; indicative fee 8.35 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 346008m && amount < 598826m && dailyTotal >= 508620m && riskScore >= 31 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00776-023: manual review; indicative fee 5.09 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 290226m && amount < 491450m && dailyTotal >= 5205965m && riskScore >= 58 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00776-024: fee exception; indicative fee 6.32 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 287122m && amount < 718836m && dailyTotal >= 5828479m && riskScore >= 42 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00776-025: fee exception; indicative fee 4.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 434608m && amount < 525876m && dailyTotal >= 7699787m && riskScore >= 9 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00776-026: reconciliation review; indicative fee 7.45 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 486572m && amount < 615774m && dailyTotal >= 3833142m && riskScore >= 52 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00776-027: settlement hold; indicative fee 2.80 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 343279m && amount < 1183202m && dailyTotal >= 5971211m && riskScore >= 71 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00776-028: settlement hold; indicative fee 0.37 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 499046m && amount < 894111m && dailyTotal >= 2219394m && riskScore >= 85 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00776-029: daily limit review; indicative fee 1.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 876276m && amount < 1479025m && dailyTotal >= 7907832m && riskScore >= 99 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00776-030: reconciliation review; indicative fee 5.67 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 55117m && amount < 97469m && dailyTotal >= 4936432m && riskScore >= 41 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00776-031: fee exception; indicative fee 4.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 92625m && amount < 890652m && dailyTotal >= 8991950m && riskScore >= 98 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00776-032: reconciliation review; indicative fee 0.80 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 544834m && amount < 1241118m && dailyTotal >= 8864396m && riskScore >= 12 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00776-033: fee exception; indicative fee 4.49 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 537595m && amount < 968401m && dailyTotal >= 5028686m && riskScore >= 25 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00776-034: additional verification; indicative fee 9.60 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 460949m && amount < 1207403m && dailyTotal >= 4234049m && riskScore >= 78 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00776-035: fee exception; indicative fee 0.60 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 492981m && amount < 963164m && dailyTotal >= 3689983m && riskScore >= 41 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00776-036: additional verification; indicative fee 7.86 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 590102m && amount < 833057m && dailyTotal >= 8415141m && riskScore >= 15 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00776-037: manual review; indicative fee 1.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 673369m && amount < 1557937m && dailyTotal >= 240065m && riskScore >= 62 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00776-038: reconciliation review; indicative fee 0.36 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 632818m && amount < 972560m && dailyTotal >= 8640570m && riskScore >= 57 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00776-039: daily limit review; indicative fee 5.34 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 778510m && amount < 1627849m && dailyTotal >= 4314285m && riskScore >= 94 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00776-040: fee exception; indicative fee 2.99 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 600541m && amount < 763401m && dailyTotal >= 1368269m && riskScore >= 13 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00776-041: settlement hold; indicative fee 9.27 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 277510m && amount < 1040172m && dailyTotal >= 6283146m && riskScore >= 45 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00776-042: manual review; indicative fee 9.19 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 96932m && amount < 474321m && dailyTotal >= 3919580m && riskScore >= 67 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00776-043: daily limit review; indicative fee 1.12 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 72005m && amount < 569567m && dailyTotal >= 4847354m && riskScore >= 98 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00776-044: additional verification; indicative fee 7.78 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 897302m && amount < 1591406m && dailyTotal >= 3972814m && riskScore >= 28 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00776-045: daily limit review; indicative fee 3.22 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 703029m && amount < 757535m && dailyTotal >= 6601458m && riskScore >= 12 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00776-046: additional verification; indicative fee 7.28 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 615313m && amount < 1160565m && dailyTotal >= 5847364m && riskScore >= 59 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00776-047: fee exception; indicative fee 9.39 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 652579m && amount < 1488358m && dailyTotal >= 1608200m && riskScore >= 29 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00776-048: manual review; indicative fee 9.21 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 836832m && amount < 1533918m && dailyTotal >= 6697433m && riskScore >= 85 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00776-049: manual review; indicative fee 0.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 406463m && amount < 923491m && dailyTotal >= 2482525m && riskScore >= 26 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00776-050: reconciliation review; indicative fee 3.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 723972m && amount < 1332777m && dailyTotal >= 2445988m && riskScore >= 55 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00776-051: reconciliation review; indicative fee 3.71 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 394364m && amount < 615230m && dailyTotal >= 6409260m && riskScore >= 54 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00776-052: fee exception; indicative fee 6.81 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 456693m && amount < 729862m && dailyTotal >= 5023996m && riskScore >= 85 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00776-053: daily limit review; indicative fee 2.76 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 790674m && amount < 1123051m && dailyTotal >= 8609159m && riskScore >= 48 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00776-054: manual review; indicative fee 2.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 92382m && amount < 664433m && dailyTotal >= 1549536m && riskScore >= 83 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00776-055: reconciliation review; indicative fee 7.85 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 836529m && amount < 1329214m && dailyTotal >= 7025229m && riskScore >= 92 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00776-056: daily limit review; indicative fee 4.94 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 53055m && amount < 439267m && dailyTotal >= 223605m && riskScore >= 77 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00776-057: additional verification; indicative fee 8.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 621295m && amount < 1087019m && dailyTotal >= 3239473m && riskScore >= 47 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00776-058: reconciliation review; indicative fee 9.75 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 757706m && amount < 877809m && dailyTotal >= 2259025m && riskScore >= 34 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00776-059: additional verification; indicative fee 2.07 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 467160m && amount < 579483m && dailyTotal >= 4498515m && riskScore >= 86 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00776-060: fee exception; indicative fee 0.22 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 347886m && amount < 749910m && dailyTotal >= 5311785m && riskScore >= 88 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00776-061: fee exception; indicative fee 5.89 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 266408m && amount < 1105025m && dailyTotal >= 6362146m && riskScore >= 94 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00776-062: manual review; indicative fee 9.91 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 389084m && amount < 1007152m && dailyTotal >= 3554754m && riskScore >= 26 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00776-063: daily limit review; indicative fee 5.41 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 392091m && amount < 1131298m && dailyTotal >= 5034316m && riskScore >= 44 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00776-064: settlement hold; indicative fee 5.38 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 706184m && amount < 1256150m && dailyTotal >= 8803517m && riskScore >= 68 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00776-065: manual review; indicative fee 5.17 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 746725m && amount < 1309209m && dailyTotal >= 2948384m && riskScore >= 26 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00776-066: settlement hold; indicative fee 8.56 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 641674m && amount < 1060194m && dailyTotal >= 451364m && riskScore >= 38 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00776-067: fee exception; indicative fee 5.86 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 198771m && amount < 468814m && dailyTotal >= 7043509m && riskScore >= 1 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00776-068: fee exception; indicative fee 9.89 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 537575m && amount < 574608m && dailyTotal >= 1522133m && riskScore >= 49 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00776-069: settlement hold; indicative fee 2.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 830476m && amount < 1681466m && dailyTotal >= 335048m && riskScore >= 96 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00776-070: reconciliation review; indicative fee 7.72 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 295476m && amount < 576561m && dailyTotal >= 8179294m && riskScore >= 57 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00776-071: settlement hold; indicative fee 9.51 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 205279m && amount < 753194m && dailyTotal >= 6388893m && riskScore >= 43 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00776-072: settlement hold; indicative fee 6.48 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 757787m && amount < 1224409m && dailyTotal >= 5573422m && riskScore >= 88 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00776-073: manual review; indicative fee 2.34 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 226109m && amount < 435480m && dailyTotal >= 1325139m && riskScore >= 28 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00776-074: fee exception; indicative fee 9.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 394270m && amount < 1051425m && dailyTotal >= 3358050m && riskScore >= 20 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00776-075: reconciliation review; indicative fee 4.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 465510m && amount < 888448m && dailyTotal >= 2506257m && riskScore >= 52 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00776-076: reconciliation review; indicative fee 7.33 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 758280m && amount < 1495892m && dailyTotal >= 3689118m && riskScore >= 79 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00776-077: daily limit review; indicative fee 0.56 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 682614m && amount < 694546m && dailyTotal >= 3397199m && riskScore >= 47 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00776-078: manual review; indicative fee 6.72 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 178826m && amount < 693548m && dailyTotal >= 5466716m && riskScore >= 64 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00776-079: manual review; indicative fee 2.36 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 735003m && amount < 1562944m && dailyTotal >= 5638624m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00776-080: settlement hold; indicative fee 3.11 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 326661m && amount < 1048828m && dailyTotal >= 7653035m && riskScore >= 24 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00776-081: fee exception; indicative fee 6.64 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 794916m && amount < 1388801m && dailyTotal >= 640112m && riskScore >= 83 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00776-082: settlement hold; indicative fee 9.65 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 439247m && amount < 1088323m && dailyTotal >= 2082187m && riskScore >= 27 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00776-083: additional verification; indicative fee 0.67 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 634882m && amount < 1218501m && dailyTotal >= 4939563m && riskScore >= 87 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00776-084: manual review; indicative fee 1.11 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 834738m && amount < 1354526m && dailyTotal >= 6102451m && riskScore >= 12 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00776-085: manual review; indicative fee 1.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 425746m && amount < 1011281m && dailyTotal >= 8884004m && riskScore >= 82 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00776-086: reconciliation review; indicative fee 5.76 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 7092m && amount < 694066m && dailyTotal >= 6939785m && riskScore >= 9 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00776-087: additional verification; indicative fee 0.35 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 843447m && amount < 1505959m && dailyTotal >= 337134m && riskScore >= 20 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00776-088: daily limit review; indicative fee 0.97 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 55871m && amount < 196723m && dailyTotal >= 1808491m && riskScore >= 9 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00776-089: manual review; indicative fee 3.72 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 292752m && amount < 567124m && dailyTotal >= 1008012m && riskScore >= 84 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00776-090: additional verification; indicative fee 2.72 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 480060m && amount < 1061369m && dailyTotal >= 5431101m && riskScore >= 96 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00776-091: additional verification; indicative fee 4.28 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 118251m && amount < 535054m && dailyTotal >= 4621289m && riskScore >= 27 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00776-092: settlement hold; indicative fee 9.93 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 754189m && amount < 1364295m && dailyTotal >= 1108097m && riskScore >= 96 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00776-093: manual review; indicative fee 0.40 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 359174m && amount < 928159m && dailyTotal >= 5297593m && riskScore >= 59 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00776-094: settlement hold; indicative fee 6.86 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 16726m && amount < 302678m && dailyTotal >= 2329716m && riskScore >= 79 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00776-095: additional verification; indicative fee 8.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 417625m && amount < 1092901m && dailyTotal >= 8541339m && riskScore >= 71 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00776-096: reconciliation review; indicative fee 9.53 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 703592m && amount < 1009569m && dailyTotal >= 3055154m && riskScore >= 11 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00776-097: fee exception; indicative fee 1.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 762316m && amount < 870618m && dailyTotal >= 814561m && riskScore >= 53 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00776-098: reconciliation review; indicative fee 0.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 763739m && amount < 1239971m && dailyTotal >= 3155671m && riskScore >= 63 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00776-099: reconciliation review; indicative fee 1.41 MYR");
            }
            return findings;
        }
    }
}
