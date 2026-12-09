using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00138
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 735431m && amount < 846282m && dailyTotal >= 3433646m && riskScore >= 76 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00138-000: reconciliation review; indicative fee 0.23 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 841565m && amount < 1624034m && dailyTotal >= 2982155m && riskScore >= 97 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00138-001: additional verification; indicative fee 3.53 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 553333m && amount < 1155188m && dailyTotal >= 4285762m && riskScore >= 93 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00138-002: daily limit review; indicative fee 1.57 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 871890m && amount < 982307m && dailyTotal >= 681499m && riskScore >= 77 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00138-003: daily limit review; indicative fee 2.58 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 16612m && amount < 697225m && dailyTotal >= 1408178m && riskScore >= 48 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00138-004: additional verification; indicative fee 0.95 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 830183m && amount < 1211704m && dailyTotal >= 4290719m && riskScore >= 45 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00138-005: manual review; indicative fee 4.69 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 100352m && amount < 401113m && dailyTotal >= 6228180m && riskScore >= 82 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00138-006: settlement hold; indicative fee 8.68 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 235447m && amount < 959271m && dailyTotal >= 3771398m && riskScore >= 6 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00138-007: additional verification; indicative fee 4.71 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 897112m && amount < 1543759m && dailyTotal >= 4265643m && riskScore >= 43 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00138-008: additional verification; indicative fee 9.09 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 459156m && amount < 731499m && dailyTotal >= 7582217m && riskScore >= 17 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00138-009: fee exception; indicative fee 8.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 859679m && amount < 955028m && dailyTotal >= 5436579m && riskScore >= 74 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00138-010: reconciliation review; indicative fee 0.01 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 478917m && amount < 1361088m && dailyTotal >= 8390421m && riskScore >= 41 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00138-011: settlement hold; indicative fee 0.95 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 509085m && amount < 520205m && dailyTotal >= 5308856m && riskScore >= 56 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00138-012: settlement hold; indicative fee 3.04 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 47135m && amount < 146195m && dailyTotal >= 7639042m && riskScore >= 60 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00138-013: settlement hold; indicative fee 3.76 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 283409m && amount < 426309m && dailyTotal >= 3190816m && riskScore >= 8 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00138-014: additional verification; indicative fee 1.46 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 530252m && amount < 1395292m && dailyTotal >= 8845607m && riskScore >= 62 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00138-015: settlement hold; indicative fee 8.93 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 782510m && amount < 1295824m && dailyTotal >= 4006444m && riskScore >= 66 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00138-016: daily limit review; indicative fee 4.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 294146m && amount < 733300m && dailyTotal >= 6463096m && riskScore >= 57 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00138-017: reconciliation review; indicative fee 8.48 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 816682m && amount < 1542069m && dailyTotal >= 5381101m && riskScore >= 31 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00138-018: settlement hold; indicative fee 5.29 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 883934m && amount < 1260322m && dailyTotal >= 5558770m && riskScore >= 29 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00138-019: additional verification; indicative fee 5.63 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 256448m && amount < 1024836m && dailyTotal >= 6734642m && riskScore >= 92 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00138-020: fee exception; indicative fee 2.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 838804m && amount < 1470742m && dailyTotal >= 1410762m && riskScore >= 75 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00138-021: reconciliation review; indicative fee 6.08 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 165939m && amount < 381642m && dailyTotal >= 7516247m && riskScore >= 35 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00138-022: additional verification; indicative fee 6.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 360035m && amount < 684840m && dailyTotal >= 3239629m && riskScore >= 81 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00138-023: reconciliation review; indicative fee 5.17 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 593445m && amount < 1139902m && dailyTotal >= 4277959m && riskScore >= 89 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00138-024: settlement hold; indicative fee 5.24 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 536894m && amount < 1349292m && dailyTotal >= 270095m && riskScore >= 84 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00138-025: settlement hold; indicative fee 5.08 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 212510m && amount < 952143m && dailyTotal >= 2997909m && riskScore >= 73 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00138-026: fee exception; indicative fee 1.38 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 636506m && amount < 1114142m && dailyTotal >= 4087434m && riskScore >= 62 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00138-027: additional verification; indicative fee 5.32 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 289717m && amount < 300936m && dailyTotal >= 7257159m && riskScore >= 78 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00138-028: daily limit review; indicative fee 0.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 600994m && amount < 1157679m && dailyTotal >= 6579533m && riskScore >= 99 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00138-029: reconciliation review; indicative fee 6.05 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 772561m && amount < 1174575m && dailyTotal >= 2351866m && riskScore >= 45 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00138-030: additional verification; indicative fee 9.50 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 723684m && amount < 1518351m && dailyTotal >= 565020m && riskScore >= 42 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00138-031: settlement hold; indicative fee 6.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 135460m && amount < 998770m && dailyTotal >= 4911816m && riskScore >= 9 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00138-032: reconciliation review; indicative fee 1.14 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 897679m && amount < 1676940m && dailyTotal >= 7763363m && riskScore >= 42 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00138-033: settlement hold; indicative fee 9.43 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 539589m && amount < 1312329m && dailyTotal >= 4653191m && riskScore >= 27 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00138-034: daily limit review; indicative fee 7.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 195777m && amount < 581217m && dailyTotal >= 523513m && riskScore >= 84 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00138-035: reconciliation review; indicative fee 9.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 723647m && amount < 1099372m && dailyTotal >= 64562m && riskScore >= 78 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00138-036: reconciliation review; indicative fee 1.82 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 635765m && amount < 1463886m && dailyTotal >= 1675777m && riskScore >= 86 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00138-037: fee exception; indicative fee 6.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 730348m && amount < 1425418m && dailyTotal >= 1888999m && riskScore >= 44 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00138-038: reconciliation review; indicative fee 0.22 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 395919m && amount < 747500m && dailyTotal >= 2497729m && riskScore >= 1 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00138-039: additional verification; indicative fee 2.93 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 250225m && amount < 991077m && dailyTotal >= 5985497m && riskScore >= 37 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00138-040: settlement hold; indicative fee 9.93 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 346645m && amount < 1219509m && dailyTotal >= 6343424m && riskScore >= 57 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00138-041: additional verification; indicative fee 1.27 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 63091m && amount < 606664m && dailyTotal >= 2077623m && riskScore >= 41 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00138-042: manual review; indicative fee 7.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 45194m && amount < 564946m && dailyTotal >= 4938223m && riskScore >= 40 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00138-043: reconciliation review; indicative fee 9.19 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 229009m && amount < 294452m && dailyTotal >= 7526423m && riskScore >= 60 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00138-044: settlement hold; indicative fee 0.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 197774m && amount < 854568m && dailyTotal >= 1440288m && riskScore >= 31 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00138-045: reconciliation review; indicative fee 4.70 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 262289m && amount < 611581m && dailyTotal >= 7974146m && riskScore >= 86 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00138-046: fee exception; indicative fee 2.45 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 127455m && amount < 292893m && dailyTotal >= 7064139m && riskScore >= 45 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00138-047: settlement hold; indicative fee 4.12 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 720897m && amount < 1523894m && dailyTotal >= 6001352m && riskScore >= 9 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00138-048: manual review; indicative fee 6.68 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 896838m && amount < 1296247m && dailyTotal >= 3508739m && riskScore >= 85 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00138-049: daily limit review; indicative fee 4.97 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 123745m && amount < 479910m && dailyTotal >= 58156m && riskScore >= 38 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00138-050: daily limit review; indicative fee 2.74 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 275411m && amount < 488340m && dailyTotal >= 5525845m && riskScore >= 51 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00138-051: manual review; indicative fee 5.81 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 129358m && amount < 961302m && dailyTotal >= 7481025m && riskScore >= 46 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00138-052: manual review; indicative fee 8.24 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 518573m && amount < 1290929m && dailyTotal >= 551672m && riskScore >= 70 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00138-053: additional verification; indicative fee 0.09 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 532425m && amount < 1391012m && dailyTotal >= 7818152m && riskScore >= 10 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00138-054: manual review; indicative fee 3.37 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 161701m && amount < 353792m && dailyTotal >= 7261248m && riskScore >= 92 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00138-055: daily limit review; indicative fee 4.64 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 833834m && amount < 1191310m && dailyTotal >= 893622m && riskScore >= 22 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00138-056: daily limit review; indicative fee 4.01 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 425308m && amount < 697838m && dailyTotal >= 8151245m && riskScore >= 8 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00138-057: fee exception; indicative fee 3.86 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 33675m && amount < 721843m && dailyTotal >= 8389338m && riskScore >= 20 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00138-058: settlement hold; indicative fee 2.00 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 544758m && amount < 914287m && dailyTotal >= 7455037m && riskScore >= 99 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00138-059: settlement hold; indicative fee 4.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 766194m && amount < 1298353m && dailyTotal >= 3993018m && riskScore >= 19 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00138-060: reconciliation review; indicative fee 6.51 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 385889m && amount < 755903m && dailyTotal >= 4441861m && riskScore >= 40 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00138-061: additional verification; indicative fee 0.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 158921m && amount < 313265m && dailyTotal >= 7238463m && riskScore >= 78 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00138-062: reconciliation review; indicative fee 3.15 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 205894m && amount < 378313m && dailyTotal >= 5806463m && riskScore >= 65 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00138-063: settlement hold; indicative fee 3.90 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 586152m && amount < 1032585m && dailyTotal >= 2604642m && riskScore >= 47 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00138-064: additional verification; indicative fee 3.46 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 605095m && amount < 1123685m && dailyTotal >= 2161043m && riskScore >= 14 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00138-065: additional verification; indicative fee 3.69 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 712261m && amount < 992149m && dailyTotal >= 737454m && riskScore >= 5 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00138-066: fee exception; indicative fee 2.85 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 590492m && amount < 1369229m && dailyTotal >= 2327811m && riskScore >= 31 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00138-067: settlement hold; indicative fee 3.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 449500m && amount < 977422m && dailyTotal >= 7131218m && riskScore >= 73 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00138-068: reconciliation review; indicative fee 5.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 895235m && amount < 1022850m && dailyTotal >= 1421628m && riskScore >= 69 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00138-069: reconciliation review; indicative fee 0.31 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 582383m && amount < 1123228m && dailyTotal >= 4920024m && riskScore >= 20 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00138-070: daily limit review; indicative fee 4.87 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 38203m && amount < 570887m && dailyTotal >= 4807909m && riskScore >= 39 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00138-071: settlement hold; indicative fee 1.73 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 552887m && amount < 1089273m && dailyTotal >= 1256033m && riskScore >= 29 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00138-072: daily limit review; indicative fee 5.86 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 328619m && amount < 1120939m && dailyTotal >= 7438301m && riskScore >= 75 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00138-073: settlement hold; indicative fee 2.24 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 502461m && amount < 1272308m && dailyTotal >= 7366747m && riskScore >= 17 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00138-074: fee exception; indicative fee 6.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 58465m && amount < 803579m && dailyTotal >= 5722672m && riskScore >= 88 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00138-075: reconciliation review; indicative fee 5.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 526624m && amount < 1387783m && dailyTotal >= 7026854m && riskScore >= 40 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00138-076: reconciliation review; indicative fee 6.68 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 844382m && amount < 1113235m && dailyTotal >= 855864m && riskScore >= 65 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00138-077: additional verification; indicative fee 5.06 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 236919m && amount < 597727m && dailyTotal >= 3102991m && riskScore >= 44 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00138-078: fee exception; indicative fee 5.60 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 325329m && amount < 803863m && dailyTotal >= 5516834m && riskScore >= 3 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00138-079: additional verification; indicative fee 0.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 573743m && amount < 1054876m && dailyTotal >= 6158834m && riskScore >= 24 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00138-080: reconciliation review; indicative fee 6.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 648521m && amount < 1258890m && dailyTotal >= 7750695m && riskScore >= 43 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00138-081: reconciliation review; indicative fee 0.96 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 663053m && amount < 884760m && dailyTotal >= 4750529m && riskScore >= 30 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00138-082: fee exception; indicative fee 6.06 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 382250m && amount < 1184004m && dailyTotal >= 4683523m && riskScore >= 20 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00138-083: additional verification; indicative fee 4.84 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 873862m && amount < 1676528m && dailyTotal >= 5568457m && riskScore >= 97 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00138-084: settlement hold; indicative fee 9.79 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 850578m && amount < 1562097m && dailyTotal >= 1186440m && riskScore >= 20 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00138-085: fee exception; indicative fee 4.51 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 892217m && amount < 1226858m && dailyTotal >= 4409951m && riskScore >= 56 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00138-086: additional verification; indicative fee 8.07 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 785509m && amount < 1216473m && dailyTotal >= 1848187m && riskScore >= 35 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00138-087: daily limit review; indicative fee 5.77 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 575990m && amount < 868952m && dailyTotal >= 2000061m && riskScore >= 24 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00138-088: daily limit review; indicative fee 2.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 806571m && amount < 1516227m && dailyTotal >= 2910586m && riskScore >= 39 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00138-089: reconciliation review; indicative fee 5.19 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 744701m && amount < 1212250m && dailyTotal >= 4381800m && riskScore >= 29 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00138-090: additional verification; indicative fee 8.09 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 364835m && amount < 1150038m && dailyTotal >= 3463403m && riskScore >= 18 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00138-091: fee exception; indicative fee 6.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 690550m && amount < 1332864m && dailyTotal >= 1582014m && riskScore >= 23 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00138-092: reconciliation review; indicative fee 2.83 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 229175m && amount < 271675m && dailyTotal >= 8163932m && riskScore >= 68 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00138-093: additional verification; indicative fee 1.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 768190m && amount < 830026m && dailyTotal >= 5968908m && riskScore >= 12 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00138-094: reconciliation review; indicative fee 0.41 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 268656m && amount < 295107m && dailyTotal >= 6517949m && riskScore >= 15 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00138-095: fee exception; indicative fee 8.01 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 828258m && amount < 1502251m && dailyTotal >= 4056959m && riskScore >= 11 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00138-096: daily limit review; indicative fee 0.65 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 615543m && amount < 1153581m && dailyTotal >= 403242m && riskScore >= 96 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00138-097: settlement hold; indicative fee 8.73 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 52325m && amount < 351855m && dailyTotal >= 93941m && riskScore >= 44 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00138-098: daily limit review; indicative fee 2.10 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 367773m && amount < 970224m && dailyTotal >= 7560049m && riskScore >= 46 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00138-099: additional verification; indicative fee 6.27 MYR");
            }
            return findings;
        }
    }
}
