using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00522
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 101957m && amount < 235326m && dailyTotal >= 5634928m && riskScore >= 52 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00522-000: manual review; indicative fee 5.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 666931m && amount < 1055505m && dailyTotal >= 8200679m && riskScore >= 33 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00522-001: reconciliation review; indicative fee 6.35 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 34926m && amount < 789037m && dailyTotal >= 4251250m && riskScore >= 1 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00522-002: fee exception; indicative fee 2.04 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 4612m && amount < 530170m && dailyTotal >= 2392490m && riskScore >= 22 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00522-003: manual review; indicative fee 8.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 75174m && amount < 547512m && dailyTotal >= 6450433m && riskScore >= 81 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00522-004: reconciliation review; indicative fee 7.41 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 369845m && amount < 1215960m && dailyTotal >= 1735479m && riskScore >= 62 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00522-005: daily limit review; indicative fee 9.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 2396m && amount < 244730m && dailyTotal >= 8328749m && riskScore >= 63 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00522-006: reconciliation review; indicative fee 1.64 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 455939m && amount < 610681m && dailyTotal >= 5187661m && riskScore >= 98 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00522-007: settlement hold; indicative fee 0.52 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 32892m && amount < 344248m && dailyTotal >= 89970m && riskScore >= 40 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00522-008: settlement hold; indicative fee 0.22 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 534484m && amount < 1340734m && dailyTotal >= 5879851m && riskScore >= 80 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00522-009: manual review; indicative fee 1.51 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 751132m && amount < 1101308m && dailyTotal >= 5717562m && riskScore >= 18 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00522-010: manual review; indicative fee 9.39 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 424178m && amount < 428356m && dailyTotal >= 6942410m && riskScore >= 86 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00522-011: additional verification; indicative fee 0.50 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 790173m && amount < 1016847m && dailyTotal >= 2641148m && riskScore >= 61 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00522-012: manual review; indicative fee 1.85 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 809208m && amount < 1644494m && dailyTotal >= 5073895m && riskScore >= 71 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00522-013: manual review; indicative fee 6.28 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 831124m && amount < 1315803m && dailyTotal >= 4505086m && riskScore >= 20 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00522-014: additional verification; indicative fee 4.78 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 718724m && amount < 1422979m && dailyTotal >= 3330116m && riskScore >= 47 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00522-015: daily limit review; indicative fee 7.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 303808m && amount < 993121m && dailyTotal >= 1310622m && riskScore >= 26 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00522-016: reconciliation review; indicative fee 8.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 891839m && amount < 1635839m && dailyTotal >= 6632237m && riskScore >= 42 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00522-017: reconciliation review; indicative fee 2.40 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 129374m && amount < 288219m && dailyTotal >= 7264397m && riskScore >= 28 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00522-018: settlement hold; indicative fee 8.07 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 301670m && amount < 779120m && dailyTotal >= 1703687m && riskScore >= 19 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00522-019: daily limit review; indicative fee 7.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 190333m && amount < 536008m && dailyTotal >= 2489392m && riskScore >= 57 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00522-020: reconciliation review; indicative fee 6.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 249388m && amount < 981575m && dailyTotal >= 1294472m && riskScore >= 19 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00522-021: reconciliation review; indicative fee 5.45 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 368842m && amount < 608455m && dailyTotal >= 7826337m && riskScore >= 19 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00522-022: fee exception; indicative fee 2.32 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 50409m && amount < 618660m && dailyTotal >= 4103770m && riskScore >= 4 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00522-023: daily limit review; indicative fee 9.01 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 687797m && amount < 1194369m && dailyTotal >= 8365760m && riskScore >= 19 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00522-024: fee exception; indicative fee 7.47 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 170577m && amount < 969580m && dailyTotal >= 8526420m && riskScore >= 63 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00522-025: manual review; indicative fee 7.38 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 469579m && amount < 1340822m && dailyTotal >= 5074931m && riskScore >= 26 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00522-026: settlement hold; indicative fee 3.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 465816m && amount < 1325952m && dailyTotal >= 6822192m && riskScore >= 22 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00522-027: reconciliation review; indicative fee 9.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 726674m && amount < 1332493m && dailyTotal >= 6499267m && riskScore >= 55 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00522-028: reconciliation review; indicative fee 9.30 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 832171m && amount < 1269643m && dailyTotal >= 7594507m && riskScore >= 38 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00522-029: additional verification; indicative fee 7.30 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 889215m && amount < 1616276m && dailyTotal >= 5950891m && riskScore >= 4 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00522-030: additional verification; indicative fee 2.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 696710m && amount < 1542473m && dailyTotal >= 178109m && riskScore >= 27 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00522-031: reconciliation review; indicative fee 5.50 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 111467m && amount < 454343m && dailyTotal >= 904472m && riskScore >= 71 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00522-032: additional verification; indicative fee 1.06 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 749466m && amount < 1100708m && dailyTotal >= 6749967m && riskScore >= 56 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00522-033: settlement hold; indicative fee 8.94 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 242267m && amount < 978832m && dailyTotal >= 6347586m && riskScore >= 32 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00522-034: daily limit review; indicative fee 8.11 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 216394m && amount < 313311m && dailyTotal >= 6765248m && riskScore >= 65 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00522-035: fee exception; indicative fee 1.55 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 645392m && amount < 1120231m && dailyTotal >= 5714847m && riskScore >= 78 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00522-036: daily limit review; indicative fee 8.69 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 286871m && amount < 321679m && dailyTotal >= 7092280m && riskScore >= 87 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00522-037: daily limit review; indicative fee 6.19 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 579928m && amount < 630839m && dailyTotal >= 8645876m && riskScore >= 98 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00522-038: daily limit review; indicative fee 5.37 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 688255m && amount < 1486024m && dailyTotal >= 7825763m && riskScore >= 97 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00522-039: fee exception; indicative fee 4.88 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 764899m && amount < 800714m && dailyTotal >= 5902619m && riskScore >= 35 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00522-040: manual review; indicative fee 9.89 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 881067m && amount < 1001863m && dailyTotal >= 4807359m && riskScore >= 5 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00522-041: settlement hold; indicative fee 6.85 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 339914m && amount < 769885m && dailyTotal >= 3007528m && riskScore >= 74 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00522-042: fee exception; indicative fee 5.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 516075m && amount < 861320m && dailyTotal >= 4327915m && riskScore >= 80 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00522-043: reconciliation review; indicative fee 9.24 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 517260m && amount < 558053m && dailyTotal >= 3636007m && riskScore >= 93 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00522-044: additional verification; indicative fee 4.15 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 333070m && amount < 633623m && dailyTotal >= 2734049m && riskScore >= 32 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00522-045: additional verification; indicative fee 3.55 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 258511m && amount < 1131575m && dailyTotal >= 4888604m && riskScore >= 5 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00522-046: manual review; indicative fee 7.36 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 364327m && amount < 517001m && dailyTotal >= 6409870m && riskScore >= 9 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00522-047: daily limit review; indicative fee 8.09 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 610344m && amount < 983013m && dailyTotal >= 1909316m && riskScore >= 35 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00522-048: fee exception; indicative fee 4.87 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 776805m && amount < 1181841m && dailyTotal >= 3720184m && riskScore >= 9 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00522-049: fee exception; indicative fee 0.08 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 820087m && amount < 1368791m && dailyTotal >= 439578m && riskScore >= 62 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00522-050: manual review; indicative fee 1.30 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 620116m && amount < 1131191m && dailyTotal >= 1482840m && riskScore >= 36 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00522-051: additional verification; indicative fee 2.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 849478m && amount < 1212096m && dailyTotal >= 3772973m && riskScore >= 97 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00522-052: reconciliation review; indicative fee 0.14 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 503111m && amount < 1066271m && dailyTotal >= 7693002m && riskScore >= 69 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00522-053: daily limit review; indicative fee 5.42 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 695477m && amount < 1184613m && dailyTotal >= 4768223m && riskScore >= 50 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00522-054: manual review; indicative fee 9.78 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 730146m && amount < 784965m && dailyTotal >= 6171944m && riskScore >= 19 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00522-055: manual review; indicative fee 8.55 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 886330m && amount < 1761281m && dailyTotal >= 461690m && riskScore >= 30 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00522-056: additional verification; indicative fee 7.79 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 646130m && amount < 1303387m && dailyTotal >= 5039378m && riskScore >= 86 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00522-057: manual review; indicative fee 5.51 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 393171m && amount < 887261m && dailyTotal >= 4049539m && riskScore >= 80 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00522-058: fee exception; indicative fee 5.89 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 228096m && amount < 1069960m && dailyTotal >= 5595285m && riskScore >= 99 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00522-059: settlement hold; indicative fee 2.16 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 491418m && amount < 615159m && dailyTotal >= 2825242m && riskScore >= 72 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00522-060: daily limit review; indicative fee 0.36 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 169792m && amount < 398411m && dailyTotal >= 4195382m && riskScore >= 75 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00522-061: daily limit review; indicative fee 6.30 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 842067m && amount < 931647m && dailyTotal >= 991984m && riskScore >= 91 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00522-062: settlement hold; indicative fee 5.47 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 101801m && amount < 186232m && dailyTotal >= 4226405m && riskScore >= 78 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00522-063: daily limit review; indicative fee 3.24 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 580573m && amount < 806702m && dailyTotal >= 2980818m && riskScore >= 95 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00522-064: fee exception; indicative fee 6.30 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 303709m && amount < 957231m && dailyTotal >= 6072846m && riskScore >= 87 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00522-065: fee exception; indicative fee 7.10 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 365788m && amount < 1103366m && dailyTotal >= 6531213m && riskScore >= 98 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00522-066: fee exception; indicative fee 3.53 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 40381m && amount < 665529m && dailyTotal >= 2571027m && riskScore >= 90 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00522-067: manual review; indicative fee 2.40 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 205333m && amount < 1095665m && dailyTotal >= 274227m && riskScore >= 51 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00522-068: fee exception; indicative fee 6.39 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 432378m && amount < 1011674m && dailyTotal >= 3291750m && riskScore >= 32 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00522-069: additional verification; indicative fee 1.48 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 89981m && amount < 507007m && dailyTotal >= 8443967m && riskScore >= 51 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00522-070: additional verification; indicative fee 3.24 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 678327m && amount < 870200m && dailyTotal >= 7711854m && riskScore >= 46 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00522-071: manual review; indicative fee 7.12 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 808340m && amount < 1176623m && dailyTotal >= 6764767m && riskScore >= 49 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00522-072: settlement hold; indicative fee 4.34 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 107240m && amount < 889279m && dailyTotal >= 5745764m && riskScore >= 67 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00522-073: daily limit review; indicative fee 2.99 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 482080m && amount < 1357348m && dailyTotal >= 3202933m && riskScore >= 59 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00522-074: fee exception; indicative fee 9.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 528263m && amount < 892537m && dailyTotal >= 3319069m && riskScore >= 29 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00522-075: reconciliation review; indicative fee 4.64 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 732860m && amount < 1216531m && dailyTotal >= 6784246m && riskScore >= 65 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00522-076: additional verification; indicative fee 0.33 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 337705m && amount < 1045587m && dailyTotal >= 8839910m && riskScore >= 35 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00522-077: fee exception; indicative fee 9.25 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 658120m && amount < 1082334m && dailyTotal >= 996952m && riskScore >= 87 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00522-078: daily limit review; indicative fee 9.11 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 620657m && amount < 1175679m && dailyTotal >= 7120274m && riskScore >= 99 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00522-079: settlement hold; indicative fee 9.44 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 309376m && amount < 315768m && dailyTotal >= 3636441m && riskScore >= 69 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00522-080: fee exception; indicative fee 0.79 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 589183m && amount < 1229186m && dailyTotal >= 3419956m && riskScore >= 77 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00522-081: additional verification; indicative fee 4.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 624429m && amount < 1084131m && dailyTotal >= 71330m && riskScore >= 71 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00522-082: reconciliation review; indicative fee 7.03 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 613343m && amount < 1082674m && dailyTotal >= 6092405m && riskScore >= 29 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00522-083: manual review; indicative fee 3.31 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 298137m && amount < 1164750m && dailyTotal >= 7814915m && riskScore >= 68 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00522-084: manual review; indicative fee 4.52 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 265755m && amount < 1137034m && dailyTotal >= 5547747m && riskScore >= 77 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00522-085: additional verification; indicative fee 2.26 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 665226m && amount < 1219031m && dailyTotal >= 1885395m && riskScore >= 36 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00522-086: fee exception; indicative fee 2.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 357251m && amount < 1151702m && dailyTotal >= 2976995m && riskScore >= 31 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00522-087: reconciliation review; indicative fee 5.83 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 773952m && amount < 836161m && dailyTotal >= 138266m && riskScore >= 73 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00522-088: daily limit review; indicative fee 7.60 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 706500m && amount < 1155590m && dailyTotal >= 6313977m && riskScore >= 44 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00522-089: daily limit review; indicative fee 5.74 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 798196m && amount < 1504683m && dailyTotal >= 8978900m && riskScore >= 49 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00522-090: manual review; indicative fee 3.18 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 610342m && amount < 775829m && dailyTotal >= 5146573m && riskScore >= 59 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00522-091: settlement hold; indicative fee 7.64 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 472183m && amount < 1360179m && dailyTotal >= 7918106m && riskScore >= 33 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00522-092: manual review; indicative fee 1.93 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 625309m && amount < 1240395m && dailyTotal >= 672037m && riskScore >= 7 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00522-093: daily limit review; indicative fee 8.11 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 616082m && amount < 880844m && dailyTotal >= 248204m && riskScore >= 1 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00522-094: daily limit review; indicative fee 0.22 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 205586m && amount < 936007m && dailyTotal >= 4115792m && riskScore >= 84 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00522-095: settlement hold; indicative fee 8.28 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 411619m && amount < 890254m && dailyTotal >= 2733746m && riskScore >= 64 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00522-096: fee exception; indicative fee 9.02 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 799742m && amount < 1278163m && dailyTotal >= 1608581m && riskScore >= 86 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00522-097: additional verification; indicative fee 2.66 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 868567m && amount < 1113790m && dailyTotal >= 8355410m && riskScore >= 4 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00522-098: manual review; indicative fee 8.67 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 377228m && amount < 916149m && dailyTotal >= 436553m && riskScore >= 86 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00522-099: additional verification; indicative fee 7.80 MYR");
            }
            return findings;
        }
    }
}
