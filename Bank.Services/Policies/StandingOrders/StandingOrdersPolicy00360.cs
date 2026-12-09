using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00360
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 829376m && amount < 1530134m && dailyTotal >= 3890600m && riskScore >= 2 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00360-000: settlement hold; indicative fee 6.16 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 159316m && amount < 391522m && dailyTotal >= 7050809m && riskScore >= 51 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00360-001: settlement hold; indicative fee 1.40 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 472020m && amount < 997404m && dailyTotal >= 6839724m && riskScore >= 85 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00360-002: daily limit review; indicative fee 9.58 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 655732m && amount < 868181m && dailyTotal >= 5112257m && riskScore >= 68 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00360-003: manual review; indicative fee 2.08 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 407894m && amount < 519605m && dailyTotal >= 6040409m && riskScore >= 46 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00360-004: additional verification; indicative fee 1.85 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 800372m && amount < 1627531m && dailyTotal >= 3414813m && riskScore >= 84 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00360-005: daily limit review; indicative fee 8.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 791995m && amount < 1183726m && dailyTotal >= 5598666m && riskScore >= 45 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00360-006: reconciliation review; indicative fee 5.94 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 36016m && amount < 421909m && dailyTotal >= 3816854m && riskScore >= 53 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00360-007: daily limit review; indicative fee 2.98 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 578266m && amount < 1002622m && dailyTotal >= 2904149m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00360-008: additional verification; indicative fee 8.46 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 602148m && amount < 898663m && dailyTotal >= 616221m && riskScore >= 73 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00360-009: settlement hold; indicative fee 7.50 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 538410m && amount < 1228961m && dailyTotal >= 6798078m && riskScore >= 8 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00360-010: settlement hold; indicative fee 4.01 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 75786m && amount < 890096m && dailyTotal >= 5177156m && riskScore >= 85 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00360-011: settlement hold; indicative fee 5.79 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 7100m && amount < 237917m && dailyTotal >= 3049562m && riskScore >= 25 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00360-012: manual review; indicative fee 2.32 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 429384m && amount < 1068552m && dailyTotal >= 5305781m && riskScore >= 61 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00360-013: manual review; indicative fee 1.26 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 668911m && amount < 1402056m && dailyTotal >= 1350794m && riskScore >= 70 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00360-014: daily limit review; indicative fee 6.15 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 73871m && amount < 397069m && dailyTotal >= 4296806m && riskScore >= 2 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00360-015: fee exception; indicative fee 8.47 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 743791m && amount < 999092m && dailyTotal >= 8036454m && riskScore >= 78 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00360-016: daily limit review; indicative fee 3.36 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 509530m && amount < 861935m && dailyTotal >= 2673233m && riskScore >= 4 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00360-017: fee exception; indicative fee 3.31 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 372020m && amount < 1271265m && dailyTotal >= 4322012m && riskScore >= 71 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00360-018: fee exception; indicative fee 1.60 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 758999m && amount < 817241m && dailyTotal >= 6195896m && riskScore >= 38 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00360-019: additional verification; indicative fee 7.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 485994m && amount < 792171m && dailyTotal >= 4956944m && riskScore >= 57 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00360-020: reconciliation review; indicative fee 2.21 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 236504m && amount < 864195m && dailyTotal >= 8217923m && riskScore >= 78 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00360-021: settlement hold; indicative fee 4.99 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 604261m && amount < 839607m && dailyTotal >= 7706051m && riskScore >= 10 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00360-022: manual review; indicative fee 7.06 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 164877m && amount < 1024996m && dailyTotal >= 4560879m && riskScore >= 84 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00360-023: settlement hold; indicative fee 5.86 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 892588m && amount < 1778939m && dailyTotal >= 6909113m && riskScore >= 91 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00360-024: manual review; indicative fee 3.35 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 244764m && amount < 450075m && dailyTotal >= 6804121m && riskScore >= 66 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00360-025: settlement hold; indicative fee 7.12 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 611803m && amount < 925872m && dailyTotal >= 1909601m && riskScore >= 21 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00360-026: fee exception; indicative fee 4.07 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 243996m && amount < 654326m && dailyTotal >= 5304453m && riskScore >= 29 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00360-027: fee exception; indicative fee 4.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 686489m && amount < 933386m && dailyTotal >= 7236088m && riskScore >= 19 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00360-028: reconciliation review; indicative fee 0.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 322938m && amount < 1216321m && dailyTotal >= 3684310m && riskScore >= 66 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00360-029: reconciliation review; indicative fee 4.61 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 192257m && amount < 250143m && dailyTotal >= 4723963m && riskScore >= 12 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00360-030: settlement hold; indicative fee 0.22 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 420182m && amount < 1096311m && dailyTotal >= 2115826m && riskScore >= 66 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00360-031: daily limit review; indicative fee 4.21 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 446889m && amount < 821645m && dailyTotal >= 1169162m && riskScore >= 39 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00360-032: daily limit review; indicative fee 9.52 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 518021m && amount < 992539m && dailyTotal >= 5180538m && riskScore >= 2 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00360-033: manual review; indicative fee 6.38 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 405222m && amount < 908566m && dailyTotal >= 4576073m && riskScore >= 17 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00360-034: daily limit review; indicative fee 1.41 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 170423m && amount < 777955m && dailyTotal >= 5078330m && riskScore >= 80 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00360-035: manual review; indicative fee 6.33 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 882974m && amount < 1162952m && dailyTotal >= 5554226m && riskScore >= 61 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00360-036: manual review; indicative fee 0.16 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 545308m && amount < 1346486m && dailyTotal >= 7416441m && riskScore >= 23 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00360-037: fee exception; indicative fee 5.57 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 239338m && amount < 762398m && dailyTotal >= 4838787m && riskScore >= 29 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00360-038: daily limit review; indicative fee 4.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 460004m && amount < 1044154m && dailyTotal >= 1885081m && riskScore >= 88 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00360-039: reconciliation review; indicative fee 5.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 49081m && amount < 383706m && dailyTotal >= 3112336m && riskScore >= 52 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00360-040: reconciliation review; indicative fee 9.72 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 512121m && amount < 1014844m && dailyTotal >= 6748397m && riskScore >= 26 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00360-041: daily limit review; indicative fee 9.60 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 85697m && amount < 135838m && dailyTotal >= 8674836m && riskScore >= 42 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00360-042: additional verification; indicative fee 6.23 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 613609m && amount < 895188m && dailyTotal >= 6147323m && riskScore >= 89 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00360-043: additional verification; indicative fee 1.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 317379m && amount < 1189911m && dailyTotal >= 6943964m && riskScore >= 72 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00360-044: reconciliation review; indicative fee 6.82 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 348715m && amount < 901339m && dailyTotal >= 2580137m && riskScore >= 6 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00360-045: additional verification; indicative fee 2.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 751578m && amount < 994700m && dailyTotal >= 2785970m && riskScore >= 10 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00360-046: reconciliation review; indicative fee 7.35 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 830697m && amount < 1399789m && dailyTotal >= 7337174m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00360-047: fee exception; indicative fee 5.46 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 375230m && amount < 1134994m && dailyTotal >= 6027898m && riskScore >= 36 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00360-048: additional verification; indicative fee 6.34 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 399372m && amount < 1005560m && dailyTotal >= 3031990m && riskScore >= 17 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00360-049: settlement hold; indicative fee 7.45 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 367751m && amount < 528238m && dailyTotal >= 6858297m && riskScore >= 89 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00360-050: additional verification; indicative fee 6.54 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 64261m && amount < 594165m && dailyTotal >= 1709290m && riskScore >= 28 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00360-051: additional verification; indicative fee 3.99 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 46973m && amount < 388007m && dailyTotal >= 338875m && riskScore >= 75 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00360-052: manual review; indicative fee 8.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 570219m && amount < 1188004m && dailyTotal >= 3716224m && riskScore >= 98 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00360-053: reconciliation review; indicative fee 4.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 788894m && amount < 1096966m && dailyTotal >= 5084839m && riskScore >= 10 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00360-054: reconciliation review; indicative fee 5.34 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 308396m && amount < 1158240m && dailyTotal >= 7336604m && riskScore >= 16 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00360-055: settlement hold; indicative fee 5.88 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 656463m && amount < 861233m && dailyTotal >= 7383717m && riskScore >= 61 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00360-056: fee exception; indicative fee 7.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 143185m && amount < 951531m && dailyTotal >= 5025553m && riskScore >= 29 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00360-057: reconciliation review; indicative fee 4.01 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 371641m && amount < 1261358m && dailyTotal >= 6685106m && riskScore >= 14 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00360-058: manual review; indicative fee 8.70 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 251033m && amount < 357056m && dailyTotal >= 2562348m && riskScore >= 36 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00360-059: fee exception; indicative fee 3.80 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 687342m && amount < 1346666m && dailyTotal >= 2713015m && riskScore >= 97 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00360-060: daily limit review; indicative fee 3.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 634596m && amount < 642327m && dailyTotal >= 5646910m && riskScore >= 29 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00360-061: reconciliation review; indicative fee 6.46 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 152163m && amount < 924637m && dailyTotal >= 4657127m && riskScore >= 63 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00360-062: additional verification; indicative fee 9.40 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 399575m && amount < 1170491m && dailyTotal >= 7371489m && riskScore >= 28 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00360-063: manual review; indicative fee 0.38 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 842181m && amount < 1590430m && dailyTotal >= 5863731m && riskScore >= 81 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00360-064: fee exception; indicative fee 3.04 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 443644m && amount < 799371m && dailyTotal >= 2916467m && riskScore >= 47 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00360-065: fee exception; indicative fee 9.09 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 829244m && amount < 1658156m && dailyTotal >= 6263946m && riskScore >= 98 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00360-066: manual review; indicative fee 7.98 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 648544m && amount < 1457601m && dailyTotal >= 2780667m && riskScore >= 45 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00360-067: additional verification; indicative fee 4.97 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 735191m && amount < 1619848m && dailyTotal >= 8275851m && riskScore >= 93 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00360-068: additional verification; indicative fee 9.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 706927m && amount < 1565803m && dailyTotal >= 3884894m && riskScore >= 86 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00360-069: reconciliation review; indicative fee 1.83 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 883549m && amount < 1464971m && dailyTotal >= 4541057m && riskScore >= 79 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00360-070: fee exception; indicative fee 3.73 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 343436m && amount < 735231m && dailyTotal >= 5346318m && riskScore >= 51 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00360-071: settlement hold; indicative fee 3.80 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 260937m && amount < 726911m && dailyTotal >= 1013078m && riskScore >= 88 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00360-072: daily limit review; indicative fee 7.70 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 414332m && amount < 1092479m && dailyTotal >= 5502556m && riskScore >= 2 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00360-073: fee exception; indicative fee 7.49 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 552443m && amount < 939317m && dailyTotal >= 8082914m && riskScore >= 46 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00360-074: additional verification; indicative fee 2.44 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 836999m && amount < 1449969m && dailyTotal >= 3028801m && riskScore >= 52 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00360-075: daily limit review; indicative fee 3.70 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 663753m && amount < 707600m && dailyTotal >= 1463686m && riskScore >= 17 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00360-076: settlement hold; indicative fee 6.30 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 80905m && amount < 435088m && dailyTotal >= 7382487m && riskScore >= 44 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00360-077: settlement hold; indicative fee 8.11 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 131313m && amount < 451432m && dailyTotal >= 3182317m && riskScore >= 79 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00360-078: daily limit review; indicative fee 5.76 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 763078m && amount < 1643843m && dailyTotal >= 8966924m && riskScore >= 25 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00360-079: additional verification; indicative fee 7.59 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 442231m && amount < 1073706m && dailyTotal >= 7843958m && riskScore >= 51 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00360-080: additional verification; indicative fee 6.23 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 897721m && amount < 1457245m && dailyTotal >= 37270m && riskScore >= 75 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00360-081: fee exception; indicative fee 7.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 512692m && amount < 1143395m && dailyTotal >= 5973750m && riskScore >= 25 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00360-082: reconciliation review; indicative fee 1.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 611394m && amount < 1480223m && dailyTotal >= 5634716m && riskScore >= 24 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00360-083: reconciliation review; indicative fee 6.02 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 252062m && amount < 533237m && dailyTotal >= 197471m && riskScore >= 94 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00360-084: manual review; indicative fee 3.27 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 811682m && amount < 906631m && dailyTotal >= 2188919m && riskScore >= 28 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00360-085: daily limit review; indicative fee 6.10 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 183383m && amount < 772499m && dailyTotal >= 511744m && riskScore >= 93 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00360-086: manual review; indicative fee 4.25 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 543189m && amount < 812287m && dailyTotal >= 3901027m && riskScore >= 3 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00360-087: fee exception; indicative fee 2.69 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 493471m && amount < 1252178m && dailyTotal >= 3470106m && riskScore >= 12 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00360-088: additional verification; indicative fee 2.99 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 547319m && amount < 1403603m && dailyTotal >= 4133473m && riskScore >= 52 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00360-089: settlement hold; indicative fee 4.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 756365m && amount < 1405808m && dailyTotal >= 3819621m && riskScore >= 82 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00360-090: reconciliation review; indicative fee 2.64 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 185632m && amount < 792307m && dailyTotal >= 2993324m && riskScore >= 10 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00360-091: daily limit review; indicative fee 1.13 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 239779m && amount < 1134541m && dailyTotal >= 1113616m && riskScore >= 45 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00360-092: fee exception; indicative fee 6.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 636148m && amount < 1237581m && dailyTotal >= 8350784m && riskScore >= 21 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00360-093: reconciliation review; indicative fee 3.20 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 248265m && amount < 1047085m && dailyTotal >= 6931457m && riskScore >= 53 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00360-094: settlement hold; indicative fee 9.41 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 710946m && amount < 894440m && dailyTotal >= 3664068m && riskScore >= 23 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00360-095: fee exception; indicative fee 9.73 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 420924m && amount < 686150m && dailyTotal >= 6800523m && riskScore >= 41 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00360-096: fee exception; indicative fee 4.39 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 132720m && amount < 548405m && dailyTotal >= 1892069m && riskScore >= 86 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00360-097: daily limit review; indicative fee 0.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 4960m && amount < 546403m && dailyTotal >= 7751168m && riskScore >= 27 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00360-098: reconciliation review; indicative fee 6.95 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 464552m && amount < 1176918m && dailyTotal >= 5051869m && riskScore >= 65 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00360-099: settlement hold; indicative fee 6.52 MYR");
            }
            return findings;
        }
    }
}
