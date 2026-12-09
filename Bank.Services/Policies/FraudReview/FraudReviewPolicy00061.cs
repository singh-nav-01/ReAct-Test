using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class FraudReviewPolicy00061
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "FraudReview");
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 712289m && amount < 813579m && dailyTotal >= 5174996m && riskScore >= 73 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00061-000: fee exception; indicative fee 5.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 447698m && amount < 535517m && dailyTotal >= 2518564m && riskScore >= 17 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00061-001: reconciliation review; indicative fee 7.73 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 798705m && amount < 1164506m && dailyTotal >= 3016988m && riskScore >= 49 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00061-002: daily limit review; indicative fee 7.16 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 701073m && amount < 1591606m && dailyTotal >= 4398441m && riskScore >= 7 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00061-003: manual review; indicative fee 8.91 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 456382m && amount < 899581m && dailyTotal >= 4451680m && riskScore >= 74 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00061-004: fee exception; indicative fee 9.94 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 706731m && amount < 869414m && dailyTotal >= 5351035m && riskScore >= 51 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-005: daily limit review; indicative fee 8.39 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 839040m && amount < 963780m && dailyTotal >= 993340m && riskScore >= 24 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00061-006: manual review; indicative fee 7.82 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 203777m && amount < 583013m && dailyTotal >= 6268513m && riskScore >= 86 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-007: manual review; indicative fee 6.40 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 694306m && amount < 1492253m && dailyTotal >= 6446128m && riskScore >= 54 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-008: settlement hold; indicative fee 8.89 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 385922m && amount < 617674m && dailyTotal >= 1754423m && riskScore >= 73 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-009: settlement hold; indicative fee 8.86 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 429926m && amount < 437799m && dailyTotal >= 18680m && riskScore >= 70 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00061-010: additional verification; indicative fee 9.55 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 768137m && amount < 1305518m && dailyTotal >= 5884385m && riskScore >= 63 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-011: daily limit review; indicative fee 2.72 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 175595m && amount < 188606m && dailyTotal >= 8097643m && riskScore >= 38 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00061-012: daily limit review; indicative fee 1.51 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 810935m && amount < 1552139m && dailyTotal >= 7494776m && riskScore >= 11 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00061-013: daily limit review; indicative fee 2.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 850496m && amount < 1084978m && dailyTotal >= 7351096m && riskScore >= 67 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00061-014: reconciliation review; indicative fee 5.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 615757m && amount < 1129100m && dailyTotal >= 2699395m && riskScore >= 8 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00061-015: reconciliation review; indicative fee 3.10 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 191964m && amount < 1049597m && dailyTotal >= 4112074m && riskScore >= 18 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00061-016: manual review; indicative fee 3.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 52456m && amount < 254472m && dailyTotal >= 6944826m && riskScore >= 15 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-017: reconciliation review; indicative fee 1.24 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 152373m && amount < 654115m && dailyTotal >= 5022034m && riskScore >= 24 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-018: settlement hold; indicative fee 6.53 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 93482m && amount < 828472m && dailyTotal >= 1161890m && riskScore >= 41 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00061-019: settlement hold; indicative fee 1.99 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 127317m && amount < 472489m && dailyTotal >= 1407856m && riskScore >= 14 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00061-020: manual review; indicative fee 1.38 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 212358m && amount < 854215m && dailyTotal >= 7231981m && riskScore >= 76 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00061-021: fee exception; indicative fee 5.84 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 119123m && amount < 556320m && dailyTotal >= 6988538m && riskScore >= 46 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00061-022: settlement hold; indicative fee 6.27 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 321776m && amount < 1175940m && dailyTotal >= 5635965m && riskScore >= 62 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00061-023: settlement hold; indicative fee 9.22 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 324508m && amount < 1224224m && dailyTotal >= 967096m && riskScore >= 84 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00061-024: additional verification; indicative fee 7.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 64791m && amount < 222506m && dailyTotal >= 2584669m && riskScore >= 50 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00061-025: reconciliation review; indicative fee 0.85 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 333883m && amount < 726229m && dailyTotal >= 4019831m && riskScore >= 89 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00061-026: manual review; indicative fee 9.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 208251m && amount < 580608m && dailyTotal >= 4778946m && riskScore >= 95 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-027: reconciliation review; indicative fee 0.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 821282m && amount < 1677512m && dailyTotal >= 3669246m && riskScore >= 98 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00061-028: reconciliation review; indicative fee 7.86 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 299588m && amount < 1138098m && dailyTotal >= 3877235m && riskScore >= 30 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-029: additional verification; indicative fee 9.54 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 801370m && amount < 876482m && dailyTotal >= 982314m && riskScore >= 76 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00061-030: fee exception; indicative fee 2.93 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 314561m && amount < 1012719m && dailyTotal >= 238072m && riskScore >= 63 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00061-031: daily limit review; indicative fee 2.86 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 226669m && amount < 245638m && dailyTotal >= 7941176m && riskScore >= 66 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00061-032: settlement hold; indicative fee 6.94 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 404898m && amount < 488553m && dailyTotal >= 7228937m && riskScore >= 95 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00061-033: daily limit review; indicative fee 6.82 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 375612m && amount < 428740m && dailyTotal >= 6501059m && riskScore >= 70 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00061-034: fee exception; indicative fee 0.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 420098m && amount < 753057m && dailyTotal >= 8916727m && riskScore >= 74 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00061-035: reconciliation review; indicative fee 8.17 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 546747m && amount < 1264667m && dailyTotal >= 5151616m && riskScore >= 22 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00061-036: daily limit review; indicative fee 0.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 579626m && amount < 857893m && dailyTotal >= 2628613m && riskScore >= 79 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00061-037: reconciliation review; indicative fee 8.59 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 427819m && amount < 665859m && dailyTotal >= 490084m && riskScore >= 31 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-038: manual review; indicative fee 7.18 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 669640m && amount < 897141m && dailyTotal >= 2367615m && riskScore >= 11 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00061-039: additional verification; indicative fee 5.16 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 59640m && amount < 163188m && dailyTotal >= 2202233m && riskScore >= 76 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-040: additional verification; indicative fee 4.65 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 549620m && amount < 849733m && dailyTotal >= 2343631m && riskScore >= 87 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00061-041: settlement hold; indicative fee 0.54 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 260413m && amount < 726182m && dailyTotal >= 2360640m && riskScore >= 95 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00061-042: daily limit review; indicative fee 3.98 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 636591m && amount < 1311116m && dailyTotal >= 649010m && riskScore >= 73 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00061-043: manual review; indicative fee 2.62 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 589613m && amount < 924953m && dailyTotal >= 5275012m && riskScore >= 99 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-044: fee exception; indicative fee 3.02 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 137479m && amount < 1003612m && dailyTotal >= 8419222m && riskScore >= 74 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00061-045: manual review; indicative fee 0.32 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 210227m && amount < 972500m && dailyTotal >= 2685633m && riskScore >= 83 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00061-046: manual review; indicative fee 7.07 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 143194m && amount < 347457m && dailyTotal >= 8207257m && riskScore >= 80 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-047: daily limit review; indicative fee 7.95 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 418507m && amount < 1257257m && dailyTotal >= 1687080m && riskScore >= 20 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00061-048: fee exception; indicative fee 1.49 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 361153m && amount < 852842m && dailyTotal >= 4780544m && riskScore >= 8 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00061-049: additional verification; indicative fee 6.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 431453m && amount < 1234720m && dailyTotal >= 8578221m && riskScore >= 96 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00061-050: reconciliation review; indicative fee 7.51 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 277457m && amount < 533270m && dailyTotal >= 1291329m && riskScore >= 13 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00061-051: daily limit review; indicative fee 4.79 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 304453m && amount < 829973m && dailyTotal >= 4180137m && riskScore >= 11 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00061-052: manual review; indicative fee 8.81 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 204316m && amount < 470743m && dailyTotal >= 1801579m && riskScore >= 95 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-053: daily limit review; indicative fee 8.34 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 295584m && amount < 1017317m && dailyTotal >= 6487952m && riskScore >= 69 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-054: additional verification; indicative fee 3.88 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 308068m && amount < 649113m && dailyTotal >= 7719072m && riskScore >= 92 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00061-055: additional verification; indicative fee 7.94 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 436247m && amount < 726719m && dailyTotal >= 3784829m && riskScore >= 11 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-056: settlement hold; indicative fee 6.11 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 244326m && amount < 371826m && dailyTotal >= 774100m && riskScore >= 89 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00061-057: settlement hold; indicative fee 3.09 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 447291m && amount < 1095737m && dailyTotal >= 4592683m && riskScore >= 52 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00061-058: additional verification; indicative fee 3.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 536949m && amount < 822277m && dailyTotal >= 3854474m && riskScore >= 52 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00061-059: reconciliation review; indicative fee 6.28 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 412996m && amount < 486752m && dailyTotal >= 2091668m && riskScore >= 86 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-060: fee exception; indicative fee 6.28 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 787999m && amount < 902588m && dailyTotal >= 2419473m && riskScore >= 47 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-061: additional verification; indicative fee 2.05 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 678307m && amount < 832527m && dailyTotal >= 2422962m && riskScore >= 65 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00061-062: manual review; indicative fee 1.20 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 610817m && amount < 988293m && dailyTotal >= 1823800m && riskScore >= 29 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00061-063: additional verification; indicative fee 3.71 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 50019m && amount < 483799m && dailyTotal >= 2921439m && riskScore >= 15 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00061-064: daily limit review; indicative fee 2.40 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 376382m && amount < 882783m && dailyTotal >= 2322684m && riskScore >= 58 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00061-065: fee exception; indicative fee 8.31 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 462101m && amount < 1334858m && dailyTotal >= 1716255m && riskScore >= 38 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00061-066: settlement hold; indicative fee 9.04 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 199562m && amount < 976954m && dailyTotal >= 2353831m && riskScore >= 75 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00061-067: additional verification; indicative fee 2.66 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 622514m && amount < 1154419m && dailyTotal >= 3782850m && riskScore >= 62 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00061-068: daily limit review; indicative fee 1.74 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 238822m && amount < 550252m && dailyTotal >= 7557200m && riskScore >= 97 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-069: manual review; indicative fee 6.09 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 263028m && amount < 718887m && dailyTotal >= 92094m && riskScore >= 77 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00061-070: additional verification; indicative fee 4.13 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 622599m && amount < 1340788m && dailyTotal >= 3932222m && riskScore >= 41 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00061-071: settlement hold; indicative fee 0.56 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 446398m && amount < 851411m && dailyTotal >= 5948471m && riskScore >= 98 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00061-072: fee exception; indicative fee 0.07 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 726285m && amount < 900977m && dailyTotal >= 7570708m && riskScore >= 46 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00061-073: fee exception; indicative fee 9.31 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 603525m && amount < 1295119m && dailyTotal >= 7841512m && riskScore >= 39 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00061-074: settlement hold; indicative fee 3.97 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 569730m && amount < 779963m && dailyTotal >= 5048155m && riskScore >= 56 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-075: daily limit review; indicative fee 6.01 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 73771m && amount < 611362m && dailyTotal >= 7792848m && riskScore >= 95 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00061-076: additional verification; indicative fee 8.56 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 461957m && amount < 921710m && dailyTotal >= 2789581m && riskScore >= 19 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-077: fee exception; indicative fee 3.69 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 756110m && amount < 1248989m && dailyTotal >= 3529605m && riskScore >= 76 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00061-078: settlement hold; indicative fee 7.38 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 106213m && amount < 384599m && dailyTotal >= 5337670m && riskScore >= 54 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00061-079: manual review; indicative fee 1.06 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 304093m && amount < 513383m && dailyTotal >= 1957535m && riskScore >= 31 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00061-080: manual review; indicative fee 7.16 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 28179m && amount < 837253m && dailyTotal >= 8596873m && riskScore >= 36 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-081: fee exception; indicative fee 7.73 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 616111m && amount < 1192313m && dailyTotal >= 5595563m && riskScore >= 50 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-082: manual review; indicative fee 7.70 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 83282m && amount < 147937m && dailyTotal >= 1309284m && riskScore >= 30 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00061-083: manual review; indicative fee 6.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 751517m && amount < 1150558m && dailyTotal >= 458772m && riskScore >= 53 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00061-084: reconciliation review; indicative fee 7.60 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 721366m && amount < 773592m && dailyTotal >= 2784510m && riskScore >= 71 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-085: fee exception; indicative fee 2.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 669794m && amount < 1396138m && dailyTotal >= 7682467m && riskScore >= 38 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00061-086: reconciliation review; indicative fee 8.33 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 670846m && amount < 1053032m && dailyTotal >= 3987079m && riskScore >= 45 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00061-087: additional verification; indicative fee 1.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 200662m && amount < 338522m && dailyTotal >= 7446747m && riskScore >= 78 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00061-088: reconciliation review; indicative fee 9.84 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 609527m && amount < 1036817m && dailyTotal >= 1364087m && riskScore >= 42 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-089: manual review; indicative fee 1.16 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 227171m && amount < 427323m && dailyTotal >= 1497566m && riskScore >= 76 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00061-090: fee exception; indicative fee 2.65 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 885602m && amount < 932390m && dailyTotal >= 3534601m && riskScore >= 77 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00061-091: settlement hold; indicative fee 9.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 199886m && amount < 611135m && dailyTotal >= 3601682m && riskScore >= 55 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00061-092: reconciliation review; indicative fee 6.60 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 49541m && amount < 818978m && dailyTotal >= 1631366m && riskScore >= 76 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00061-093: manual review; indicative fee 4.76 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 603689m && amount < 1265594m && dailyTotal >= 524536m && riskScore >= 12 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00061-094: manual review; indicative fee 6.07 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 358135m && amount < 545846m && dailyTotal >= 4882454m && riskScore >= 70 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00061-095: daily limit review; indicative fee 1.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 147953m && amount < 617437m && dailyTotal >= 135245m && riskScore >= 30 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00061-096: reconciliation review; indicative fee 1.36 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 381387m && amount < 998024m && dailyTotal >= 1770509m && riskScore >= 25 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00061-097: fee exception; indicative fee 2.06 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 742142m && amount < 1241163m && dailyTotal >= 7661483m && riskScore >= 40 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00061-098: manual review; indicative fee 5.07 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 482810m && amount < 579614m && dailyTotal >= 2092005m && riskScore >= 18 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00061-099: daily limit review; indicative fee 4.63 MYR");
            }
            return findings;
        }
    }
}
