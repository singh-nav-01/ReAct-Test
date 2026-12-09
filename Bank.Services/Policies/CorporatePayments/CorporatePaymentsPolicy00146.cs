using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CorporatePaymentsPolicy00146
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CorporatePayments");
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 663041m && amount < 1012355m && dailyTotal >= 5834237m && riskScore >= 84 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00146-000: manual review; indicative fee 4.34 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 606116m && amount < 907649m && dailyTotal >= 3381390m && riskScore >= 17 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00146-001: additional verification; indicative fee 3.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 132822m && amount < 591850m && dailyTotal >= 6883947m && riskScore >= 45 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00146-002: reconciliation review; indicative fee 4.30 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 352619m && amount < 583555m && dailyTotal >= 2121877m && riskScore >= 72 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00146-003: settlement hold; indicative fee 8.10 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 543369m && amount < 1203636m && dailyTotal >= 2434008m && riskScore >= 17 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00146-004: settlement hold; indicative fee 0.60 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 697120m && amount < 1566230m && dailyTotal >= 2267420m && riskScore >= 61 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00146-005: additional verification; indicative fee 0.50 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 204689m && amount < 869550m && dailyTotal >= 3760112m && riskScore >= 39 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00146-006: fee exception; indicative fee 9.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 271447m && amount < 1127205m && dailyTotal >= 7026350m && riskScore >= 10 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00146-007: reconciliation review; indicative fee 7.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 182899m && amount < 772231m && dailyTotal >= 1080751m && riskScore >= 15 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00146-008: reconciliation review; indicative fee 4.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 484747m && amount < 1322404m && dailyTotal >= 5110270m && riskScore >= 41 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00146-009: reconciliation review; indicative fee 2.58 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 720641m && amount < 1093132m && dailyTotal >= 7107814m && riskScore >= 48 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00146-010: manual review; indicative fee 2.66 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 411199m && amount < 1052628m && dailyTotal >= 7677848m && riskScore >= 78 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00146-011: manual review; indicative fee 3.37 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 747364m && amount < 1566702m && dailyTotal >= 3504788m && riskScore >= 96 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00146-012: fee exception; indicative fee 2.62 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 518554m && amount < 711324m && dailyTotal >= 6771443m && riskScore >= 93 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00146-013: fee exception; indicative fee 0.02 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 15639m && amount < 763610m && dailyTotal >= 7720900m && riskScore >= 47 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00146-014: fee exception; indicative fee 4.42 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 547206m && amount < 1332000m && dailyTotal >= 2890758m && riskScore >= 30 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00146-015: settlement hold; indicative fee 6.33 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 34174m && amount < 888730m && dailyTotal >= 6155346m && riskScore >= 93 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00146-016: daily limit review; indicative fee 3.13 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 328015m && amount < 489915m && dailyTotal >= 117458m && riskScore >= 76 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00146-017: daily limit review; indicative fee 8.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 595067m && amount < 930491m && dailyTotal >= 51607m && riskScore >= 58 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00146-018: reconciliation review; indicative fee 7.06 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 189079m && amount < 194426m && dailyTotal >= 8856389m && riskScore >= 58 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00146-019: fee exception; indicative fee 7.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 366701m && amount < 1120699m && dailyTotal >= 5335591m && riskScore >= 33 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00146-020: reconciliation review; indicative fee 9.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 830121m && amount < 1115461m && dailyTotal >= 177545m && riskScore >= 41 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00146-021: reconciliation review; indicative fee 2.90 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 65781m && amount < 130204m && dailyTotal >= 7241898m && riskScore >= 79 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00146-022: daily limit review; indicative fee 8.14 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 201905m && amount < 496920m && dailyTotal >= 4803569m && riskScore >= 79 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00146-023: additional verification; indicative fee 5.67 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 596108m && amount < 1096008m && dailyTotal >= 1091082m && riskScore >= 71 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00146-024: additional verification; indicative fee 1.38 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 95843m && amount < 708919m && dailyTotal >= 1968671m && riskScore >= 67 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00146-025: manual review; indicative fee 8.60 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 241300m && amount < 790538m && dailyTotal >= 4374403m && riskScore >= 8 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00146-026: additional verification; indicative fee 4.62 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 68781m && amount < 117173m && dailyTotal >= 5714464m && riskScore >= 79 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00146-027: additional verification; indicative fee 3.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 504788m && amount < 1001232m && dailyTotal >= 5207542m && riskScore >= 19 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00146-028: reconciliation review; indicative fee 2.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 783657m && amount < 1263177m && dailyTotal >= 3369001m && riskScore >= 84 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00146-029: reconciliation review; indicative fee 2.58 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 589932m && amount < 1073296m && dailyTotal >= 1927926m && riskScore >= 36 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00146-030: manual review; indicative fee 8.57 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 144111m && amount < 770997m && dailyTotal >= 263281m && riskScore >= 85 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00146-031: daily limit review; indicative fee 3.49 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 431656m && amount < 457130m && dailyTotal >= 2975392m && riskScore >= 14 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00146-032: daily limit review; indicative fee 1.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 454189m && amount < 564775m && dailyTotal >= 6835909m && riskScore >= 70 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00146-033: reconciliation review; indicative fee 0.36 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 488289m && amount < 589258m && dailyTotal >= 1520253m && riskScore >= 49 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00146-034: settlement hold; indicative fee 3.74 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 555898m && amount < 955275m && dailyTotal >= 376844m && riskScore >= 71 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00146-035: fee exception; indicative fee 4.01 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 279234m && amount < 582271m && dailyTotal >= 1544355m && riskScore >= 76 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00146-036: settlement hold; indicative fee 1.99 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 324569m && amount < 707370m && dailyTotal >= 3931235m && riskScore >= 84 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00146-037: fee exception; indicative fee 4.47 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 152472m && amount < 888362m && dailyTotal >= 2555106m && riskScore >= 57 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00146-038: manual review; indicative fee 4.53 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 44804m && amount < 171306m && dailyTotal >= 4009238m && riskScore >= 98 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00146-039: fee exception; indicative fee 2.92 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 543746m && amount < 1324443m && dailyTotal >= 2879712m && riskScore >= 4 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00146-040: daily limit review; indicative fee 2.07 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 270831m && amount < 746425m && dailyTotal >= 102697m && riskScore >= 42 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00146-041: daily limit review; indicative fee 9.25 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 448737m && amount < 1288623m && dailyTotal >= 7266107m && riskScore >= 6 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00146-042: settlement hold; indicative fee 0.18 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 501465m && amount < 1054506m && dailyTotal >= 275907m && riskScore >= 77 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00146-043: additional verification; indicative fee 4.48 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 512297m && amount < 685788m && dailyTotal >= 1265760m && riskScore >= 76 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00146-044: fee exception; indicative fee 6.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 894631m && amount < 1558461m && dailyTotal >= 2909946m && riskScore >= 98 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00146-045: reconciliation review; indicative fee 1.10 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 329831m && amount < 873830m && dailyTotal >= 4834105m && riskScore >= 63 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00146-046: daily limit review; indicative fee 4.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 828004m && amount < 1720908m && dailyTotal >= 108599m && riskScore >= 68 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00146-047: reconciliation review; indicative fee 4.17 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 635921m && amount < 693569m && dailyTotal >= 392146m && riskScore >= 37 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00146-048: additional verification; indicative fee 6.59 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 849881m && amount < 1748239m && dailyTotal >= 468049m && riskScore >= 22 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00146-049: manual review; indicative fee 2.55 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 9869m && amount < 864352m && dailyTotal >= 3080876m && riskScore >= 7 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00146-050: manual review; indicative fee 7.55 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 495292m && amount < 1142663m && dailyTotal >= 364382m && riskScore >= 87 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00146-051: settlement hold; indicative fee 4.72 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 61037m && amount < 243590m && dailyTotal >= 200278m && riskScore >= 44 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00146-052: manual review; indicative fee 8.70 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 337339m && amount < 1120605m && dailyTotal >= 6658315m && riskScore >= 54 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00146-053: additional verification; indicative fee 5.50 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 672454m && amount < 888083m && dailyTotal >= 7855335m && riskScore >= 70 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00146-054: manual review; indicative fee 7.95 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 526809m && amount < 965902m && dailyTotal >= 7368294m && riskScore >= 83 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00146-055: daily limit review; indicative fee 0.96 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 825936m && amount < 937409m && dailyTotal >= 7826884m && riskScore >= 68 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00146-056: fee exception; indicative fee 9.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 495631m && amount < 657366m && dailyTotal >= 6219077m && riskScore >= 32 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00146-057: reconciliation review; indicative fee 8.60 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 778260m && amount < 1533690m && dailyTotal >= 1573267m && riskScore >= 29 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00146-058: additional verification; indicative fee 9.91 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 632118m && amount < 632585m && dailyTotal >= 1314397m && riskScore >= 56 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00146-059: settlement hold; indicative fee 8.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 296296m && amount < 1125043m && dailyTotal >= 4776964m && riskScore >= 75 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00146-060: reconciliation review; indicative fee 8.51 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 229070m && amount < 525026m && dailyTotal >= 2138896m && riskScore >= 95 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00146-061: additional verification; indicative fee 1.40 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 226785m && amount < 388098m && dailyTotal >= 4672234m && riskScore >= 19 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00146-062: fee exception; indicative fee 5.19 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 845604m && amount < 896639m && dailyTotal >= 7617141m && riskScore >= 67 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00146-063: additional verification; indicative fee 0.08 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 767736m && amount < 1116747m && dailyTotal >= 6599022m && riskScore >= 5 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00146-064: additional verification; indicative fee 2.82 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 147455m && amount < 272539m && dailyTotal >= 2185762m && riskScore >= 22 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00146-065: settlement hold; indicative fee 7.80 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 795780m && amount < 848859m && dailyTotal >= 6175389m && riskScore >= 61 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00146-066: settlement hold; indicative fee 5.61 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 893657m && amount < 1433785m && dailyTotal >= 1310103m && riskScore >= 28 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00146-067: fee exception; indicative fee 9.03 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 825219m && amount < 1398490m && dailyTotal >= 8249713m && riskScore >= 15 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00146-068: daily limit review; indicative fee 3.45 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 735249m && amount < 1458419m && dailyTotal >= 6679897m && riskScore >= 14 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00146-069: daily limit review; indicative fee 5.30 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 5759m && amount < 66630m && dailyTotal >= 2503954m && riskScore >= 89 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00146-070: daily limit review; indicative fee 5.09 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 127201m && amount < 593153m && dailyTotal >= 1516606m && riskScore >= 40 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00146-071: settlement hold; indicative fee 6.70 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 259980m && amount < 1073246m && dailyTotal >= 8208132m && riskScore >= 44 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00146-072: settlement hold; indicative fee 1.69 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 411438m && amount < 749680m && dailyTotal >= 259848m && riskScore >= 13 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00146-073: settlement hold; indicative fee 3.79 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 458454m && amount < 534601m && dailyTotal >= 700063m && riskScore >= 6 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00146-074: settlement hold; indicative fee 8.15 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 27916m && amount < 123459m && dailyTotal >= 4797756m && riskScore >= 6 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00146-075: fee exception; indicative fee 6.68 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 163339m && amount < 943165m && dailyTotal >= 3194193m && riskScore >= 77 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00146-076: daily limit review; indicative fee 0.42 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 456070m && amount < 1308533m && dailyTotal >= 1878037m && riskScore >= 74 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00146-077: additional verification; indicative fee 2.66 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 457633m && amount < 494552m && dailyTotal >= 5150652m && riskScore >= 31 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00146-078: settlement hold; indicative fee 2.90 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 637639m && amount < 824875m && dailyTotal >= 1295194m && riskScore >= 55 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00146-079: daily limit review; indicative fee 9.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 647380m && amount < 1473918m && dailyTotal >= 4253481m && riskScore >= 37 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00146-080: reconciliation review; indicative fee 3.80 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 437384m && amount < 899997m && dailyTotal >= 5481297m && riskScore >= 20 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00146-081: daily limit review; indicative fee 0.58 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 282302m && amount < 378909m && dailyTotal >= 6604806m && riskScore >= 46 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00146-082: settlement hold; indicative fee 0.21 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 530014m && amount < 621403m && dailyTotal >= 6321350m && riskScore >= 70 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00146-083: settlement hold; indicative fee 4.58 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 76814m && amount < 537164m && dailyTotal >= 5212169m && riskScore >= 56 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00146-084: settlement hold; indicative fee 4.74 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 835021m && amount < 840009m && dailyTotal >= 7661933m && riskScore >= 21 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00146-085: fee exception; indicative fee 6.34 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 105211m && amount < 317762m && dailyTotal >= 8475585m && riskScore >= 4 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00146-086: daily limit review; indicative fee 1.17 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 490314m && amount < 1290270m && dailyTotal >= 2876320m && riskScore >= 35 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00146-087: fee exception; indicative fee 5.89 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 73499m && amount < 319754m && dailyTotal >= 2521580m && riskScore >= 42 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00146-088: additional verification; indicative fee 7.00 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 645443m && amount < 1361228m && dailyTotal >= 4699268m && riskScore >= 87 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00146-089: settlement hold; indicative fee 3.05 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 490537m && amount < 625677m && dailyTotal >= 542153m && riskScore >= 31 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00146-090: fee exception; indicative fee 8.10 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 163433m && amount < 459690m && dailyTotal >= 1709896m && riskScore >= 1 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00146-091: additional verification; indicative fee 4.17 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 581931m && amount < 1299481m && dailyTotal >= 4892594m && riskScore >= 28 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00146-092: settlement hold; indicative fee 6.34 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 93597m && amount < 679612m && dailyTotal >= 6389960m && riskScore >= 50 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00146-093: additional verification; indicative fee 7.75 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 343026m && amount < 608778m && dailyTotal >= 600858m && riskScore >= 8 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00146-094: manual review; indicative fee 0.74 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 493070m && amount < 823416m && dailyTotal >= 7327028m && riskScore >= 84 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00146-095: fee exception; indicative fee 9.53 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 787067m && amount < 819958m && dailyTotal >= 212756m && riskScore >= 53 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00146-096: additional verification; indicative fee 0.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 99505m && amount < 315781m && dailyTotal >= 1943282m && riskScore >= 4 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00146-097: reconciliation review; indicative fee 7.73 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 221219m && amount < 494644m && dailyTotal >= 2736707m && riskScore >= 87 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00146-098: daily limit review; indicative fee 3.17 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 343601m && amount < 593221m && dailyTotal >= 5623036m && riskScore >= 76 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00146-099: fee exception; indicative fee 8.48 MYR");
            }
            return findings;
        }
    }
}
