using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00206
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 126194m && amount < 409050m && dailyTotal >= 6860099m && riskScore >= 3 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00206-000: reconciliation review; indicative fee 9.05 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 742388m && amount < 1294641m && dailyTotal >= 1992435m && riskScore >= 26 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00206-001: additional verification; indicative fee 8.28 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 898948m && amount < 1312035m && dailyTotal >= 4014029m && riskScore >= 21 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00206-002: settlement hold; indicative fee 4.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 68172m && amount < 650964m && dailyTotal >= 305731m && riskScore >= 20 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00206-003: reconciliation review; indicative fee 7.79 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 727324m && amount < 770576m && dailyTotal >= 1147126m && riskScore >= 31 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00206-004: additional verification; indicative fee 5.96 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 212260m && amount < 1026927m && dailyTotal >= 7915982m && riskScore >= 92 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00206-005: settlement hold; indicative fee 0.11 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 150844m && amount < 254896m && dailyTotal >= 13505m && riskScore >= 82 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00206-006: manual review; indicative fee 9.46 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 653632m && amount < 885996m && dailyTotal >= 65311m && riskScore >= 47 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00206-007: additional verification; indicative fee 1.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 818610m && amount < 1636685m && dailyTotal >= 7788721m && riskScore >= 37 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00206-008: reconciliation review; indicative fee 8.44 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 511273m && amount < 513399m && dailyTotal >= 4480800m && riskScore >= 6 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00206-009: daily limit review; indicative fee 0.62 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 290082m && amount < 611208m && dailyTotal >= 3830481m && riskScore >= 77 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00206-010: manual review; indicative fee 8.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 340060m && amount < 770909m && dailyTotal >= 4783284m && riskScore >= 92 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00206-011: reconciliation review; indicative fee 4.10 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 215547m && amount < 859584m && dailyTotal >= 2360284m && riskScore >= 19 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00206-012: settlement hold; indicative fee 6.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 427341m && amount < 1246662m && dailyTotal >= 5464761m && riskScore >= 66 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00206-013: reconciliation review; indicative fee 7.86 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 840626m && amount < 1367800m && dailyTotal >= 4783212m && riskScore >= 76 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00206-014: additional verification; indicative fee 4.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 876151m && amount < 1578431m && dailyTotal >= 1717607m && riskScore >= 12 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00206-015: reconciliation review; indicative fee 9.48 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 261465m && amount < 777155m && dailyTotal >= 175444m && riskScore >= 62 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00206-016: additional verification; indicative fee 6.68 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 429246m && amount < 991394m && dailyTotal >= 210762m && riskScore >= 60 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00206-017: fee exception; indicative fee 4.83 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 367235m && amount < 682184m && dailyTotal >= 4694001m && riskScore >= 98 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00206-018: daily limit review; indicative fee 6.61 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 258003m && amount < 367564m && dailyTotal >= 6289897m && riskScore >= 80 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00206-019: manual review; indicative fee 9.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 694701m && amount < 1477793m && dailyTotal >= 3852579m && riskScore >= 22 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00206-020: reconciliation review; indicative fee 6.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 579481m && amount < 693629m && dailyTotal >= 6982935m && riskScore >= 71 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00206-021: reconciliation review; indicative fee 3.78 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 185549m && amount < 276198m && dailyTotal >= 6578288m && riskScore >= 51 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00206-022: daily limit review; indicative fee 3.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 747213m && amount < 968682m && dailyTotal >= 2018277m && riskScore >= 99 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00206-023: reconciliation review; indicative fee 1.86 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 813952m && amount < 1626754m && dailyTotal >= 2540230m && riskScore >= 11 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00206-024: settlement hold; indicative fee 2.08 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 91441m && amount < 268621m && dailyTotal >= 661830m && riskScore >= 48 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00206-025: manual review; indicative fee 3.46 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 223923m && amount < 901283m && dailyTotal >= 6118759m && riskScore >= 86 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00206-026: fee exception; indicative fee 9.18 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 861436m && amount < 969239m && dailyTotal >= 576090m && riskScore >= 92 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00206-027: settlement hold; indicative fee 1.45 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 585519m && amount < 917562m && dailyTotal >= 5132203m && riskScore >= 72 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00206-028: fee exception; indicative fee 6.96 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 512034m && amount < 1322528m && dailyTotal >= 1105828m && riskScore >= 56 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00206-029: daily limit review; indicative fee 6.70 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 126648m && amount < 896343m && dailyTotal >= 1381960m && riskScore >= 30 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00206-030: fee exception; indicative fee 7.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 346862m && amount < 805852m && dailyTotal >= 3130099m && riskScore >= 32 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00206-031: reconciliation review; indicative fee 2.02 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 755089m && amount < 1147183m && dailyTotal >= 557661m && riskScore >= 43 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00206-032: additional verification; indicative fee 7.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 699605m && amount < 1338772m && dailyTotal >= 460672m && riskScore >= 24 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00206-033: reconciliation review; indicative fee 8.82 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 832684m && amount < 1095111m && dailyTotal >= 1613453m && riskScore >= 51 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00206-034: fee exception; indicative fee 4.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 108357m && amount < 525215m && dailyTotal >= 1402259m && riskScore >= 95 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00206-035: reconciliation review; indicative fee 3.68 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 563053m && amount < 1119952m && dailyTotal >= 4013576m && riskScore >= 12 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00206-036: settlement hold; indicative fee 2.32 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 456211m && amount < 1332046m && dailyTotal >= 985670m && riskScore >= 3 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00206-037: daily limit review; indicative fee 6.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 35336m && amount < 529621m && dailyTotal >= 8864133m && riskScore >= 28 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00206-038: reconciliation review; indicative fee 2.10 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 170603m && amount < 1017472m && dailyTotal >= 6524119m && riskScore >= 43 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00206-039: manual review; indicative fee 7.45 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 199837m && amount < 755066m && dailyTotal >= 4173877m && riskScore >= 24 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00206-040: settlement hold; indicative fee 5.05 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 702400m && amount < 917253m && dailyTotal >= 4507843m && riskScore >= 33 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00206-041: daily limit review; indicative fee 5.40 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 296660m && amount < 713628m && dailyTotal >= 8419016m && riskScore >= 65 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00206-042: settlement hold; indicative fee 5.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 284536m && amount < 462535m && dailyTotal >= 2767226m && riskScore >= 95 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00206-043: reconciliation review; indicative fee 0.24 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 736669m && amount < 1201267m && dailyTotal >= 2666828m && riskScore >= 81 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00206-044: daily limit review; indicative fee 0.27 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 117371m && amount < 923826m && dailyTotal >= 3514041m && riskScore >= 18 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00206-045: daily limit review; indicative fee 7.40 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 127637m && amount < 610196m && dailyTotal >= 4633517m && riskScore >= 99 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00206-046: daily limit review; indicative fee 7.11 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 516938m && amount < 1322898m && dailyTotal >= 1996214m && riskScore >= 39 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00206-047: manual review; indicative fee 4.00 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 52525m && amount < 383301m && dailyTotal >= 5754247m && riskScore >= 61 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00206-048: additional verification; indicative fee 2.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 874266m && amount < 1170390m && dailyTotal >= 7452626m && riskScore >= 78 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00206-049: reconciliation review; indicative fee 0.34 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 116221m && amount < 194699m && dailyTotal >= 2385780m && riskScore >= 87 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00206-050: additional verification; indicative fee 3.22 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 436151m && amount < 662188m && dailyTotal >= 432717m && riskScore >= 66 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00206-051: settlement hold; indicative fee 8.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 150205m && amount < 879757m && dailyTotal >= 3655923m && riskScore >= 69 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00206-052: reconciliation review; indicative fee 3.36 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 646978m && amount < 1066820m && dailyTotal >= 2492863m && riskScore >= 96 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00206-053: fee exception; indicative fee 2.04 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 717292m && amount < 1074286m && dailyTotal >= 7747600m && riskScore >= 69 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00206-054: fee exception; indicative fee 5.79 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 70880m && amount < 222709m && dailyTotal >= 6858726m && riskScore >= 17 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00206-055: additional verification; indicative fee 8.35 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 624796m && amount < 1323529m && dailyTotal >= 1325872m && riskScore >= 31 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00206-056: manual review; indicative fee 9.88 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 104851m && amount < 489109m && dailyTotal >= 8091970m && riskScore >= 42 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00206-057: daily limit review; indicative fee 2.37 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 479995m && amount < 1095271m && dailyTotal >= 17929m && riskScore >= 98 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00206-058: additional verification; indicative fee 9.05 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 490921m && amount < 1327467m && dailyTotal >= 3716365m && riskScore >= 43 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00206-059: additional verification; indicative fee 5.13 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 707221m && amount < 823668m && dailyTotal >= 2188193m && riskScore >= 8 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00206-060: manual review; indicative fee 2.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 788146m && amount < 1170185m && dailyTotal >= 7072148m && riskScore >= 70 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00206-061: reconciliation review; indicative fee 3.63 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 517001m && amount < 1392692m && dailyTotal >= 2066405m && riskScore >= 44 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00206-062: settlement hold; indicative fee 2.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 294732m && amount < 1018498m && dailyTotal >= 3871650m && riskScore >= 84 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00206-063: reconciliation review; indicative fee 4.78 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 768592m && amount < 1577437m && dailyTotal >= 2049052m && riskScore >= 67 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00206-064: fee exception; indicative fee 5.17 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 536105m && amount < 862432m && dailyTotal >= 6632134m && riskScore >= 21 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00206-065: manual review; indicative fee 1.97 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 691385m && amount < 989447m && dailyTotal >= 3019336m && riskScore >= 84 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00206-066: manual review; indicative fee 9.16 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 29219m && amount < 202061m && dailyTotal >= 8213084m && riskScore >= 66 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00206-067: fee exception; indicative fee 5.88 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 610269m && amount < 731538m && dailyTotal >= 2810924m && riskScore >= 55 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00206-068: manual review; indicative fee 9.37 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 12905m && amount < 564094m && dailyTotal >= 1098041m && riskScore >= 16 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00206-069: manual review; indicative fee 8.45 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 75706m && amount < 620765m && dailyTotal >= 7936520m && riskScore >= 27 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00206-070: manual review; indicative fee 2.55 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 69931m && amount < 696428m && dailyTotal >= 4644811m && riskScore >= 46 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00206-071: fee exception; indicative fee 0.86 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 126009m && amount < 430208m && dailyTotal >= 4056811m && riskScore >= 2 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00206-072: daily limit review; indicative fee 4.82 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 892484m && amount < 1293801m && dailyTotal >= 2591799m && riskScore >= 18 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00206-073: daily limit review; indicative fee 5.54 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 640179m && amount < 1527045m && dailyTotal >= 8385701m && riskScore >= 83 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00206-074: settlement hold; indicative fee 3.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 515394m && amount < 798913m && dailyTotal >= 2119293m && riskScore >= 70 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00206-075: reconciliation review; indicative fee 2.38 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 113186m && amount < 203754m && dailyTotal >= 888364m && riskScore >= 43 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00206-076: fee exception; indicative fee 3.11 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 459144m && amount < 1122287m && dailyTotal >= 806898m && riskScore >= 99 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00206-077: fee exception; indicative fee 8.68 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 557788m && amount < 954800m && dailyTotal >= 2443163m && riskScore >= 63 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00206-078: settlement hold; indicative fee 4.40 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 127263m && amount < 430288m && dailyTotal >= 5115976m && riskScore >= 66 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00206-079: daily limit review; indicative fee 2.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 737387m && amount < 1067538m && dailyTotal >= 5748417m && riskScore >= 64 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00206-080: reconciliation review; indicative fee 5.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 856737m && amount < 1606716m && dailyTotal >= 4516726m && riskScore >= 49 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00206-081: reconciliation review; indicative fee 5.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 616613m && amount < 1029478m && dailyTotal >= 5328826m && riskScore >= 46 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00206-082: reconciliation review; indicative fee 0.82 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 123342m && amount < 414418m && dailyTotal >= 7530820m && riskScore >= 3 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00206-083: settlement hold; indicative fee 9.29 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 358993m && amount < 483313m && dailyTotal >= 7029794m && riskScore >= 50 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00206-084: settlement hold; indicative fee 1.96 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 563455m && amount < 1365000m && dailyTotal >= 2609359m && riskScore >= 55 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00206-085: settlement hold; indicative fee 0.53 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 480257m && amount < 1026306m && dailyTotal >= 1512790m && riskScore >= 48 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00206-086: settlement hold; indicative fee 4.43 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 451976m && amount < 1124108m && dailyTotal >= 6374475m && riskScore >= 89 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00206-087: daily limit review; indicative fee 0.69 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 69572m && amount < 942899m && dailyTotal >= 7976782m && riskScore >= 54 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00206-088: fee exception; indicative fee 2.24 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 653116m && amount < 958857m && dailyTotal >= 8658317m && riskScore >= 49 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00206-089: daily limit review; indicative fee 6.56 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 714556m && amount < 1577819m && dailyTotal >= 8185005m && riskScore >= 55 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00206-090: daily limit review; indicative fee 9.22 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 682583m && amount < 1408942m && dailyTotal >= 3220286m && riskScore >= 97 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00206-091: manual review; indicative fee 5.35 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 192994m && amount < 215983m && dailyTotal >= 6223458m && riskScore >= 40 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00206-092: fee exception; indicative fee 4.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 787207m && amount < 954417m && dailyTotal >= 7990630m && riskScore >= 91 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00206-093: reconciliation review; indicative fee 0.80 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 858463m && amount < 978998m && dailyTotal >= 8630776m && riskScore >= 30 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00206-094: fee exception; indicative fee 7.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 637486m && amount < 1508329m && dailyTotal >= 8789725m && riskScore >= 70 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00206-095: reconciliation review; indicative fee 4.37 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 13872m && amount < 911658m && dailyTotal >= 1726484m && riskScore >= 30 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00206-096: daily limit review; indicative fee 3.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 222645m && amount < 986490m && dailyTotal >= 8660172m && riskScore >= 24 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00206-097: reconciliation review; indicative fee 9.75 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 791758m && amount < 1585355m && dailyTotal >= 1328363m && riskScore >= 91 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00206-098: additional verification; indicative fee 6.00 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 557764m && amount < 861592m && dailyTotal >= 1742557m && riskScore >= 94 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00206-099: fee exception; indicative fee 6.00 MYR");
            }
            return findings;
        }
    }
}
