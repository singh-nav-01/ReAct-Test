using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00346
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 785045m && amount < 1185046m && dailyTotal >= 4504363m && riskScore >= 16 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00346-000: manual review; indicative fee 2.44 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 840289m && amount < 1643799m && dailyTotal >= 4008202m && riskScore >= 98 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00346-001: settlement hold; indicative fee 1.57 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 162458m && amount < 169954m && dailyTotal >= 167775m && riskScore >= 32 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00346-002: settlement hold; indicative fee 3.78 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 606403m && amount < 1024293m && dailyTotal >= 7319673m && riskScore >= 85 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00346-003: daily limit review; indicative fee 0.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 812744m && amount < 1255016m && dailyTotal >= 6994785m && riskScore >= 37 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00346-004: reconciliation review; indicative fee 4.10 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 670661m && amount < 1530436m && dailyTotal >= 4060062m && riskScore >= 74 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00346-005: daily limit review; indicative fee 5.79 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 382159m && amount < 1113970m && dailyTotal >= 5265444m && riskScore >= 46 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00346-006: fee exception; indicative fee 8.62 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 354498m && amount < 589663m && dailyTotal >= 3282986m && riskScore >= 21 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00346-007: additional verification; indicative fee 4.06 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 387411m && amount < 636342m && dailyTotal >= 6703559m && riskScore >= 27 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00346-008: fee exception; indicative fee 7.26 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 72433m && amount < 875414m && dailyTotal >= 6332124m && riskScore >= 28 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00346-009: manual review; indicative fee 5.77 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 233992m && amount < 755642m && dailyTotal >= 6120029m && riskScore >= 26 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00346-010: daily limit review; indicative fee 1.65 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 52845m && amount < 399556m && dailyTotal >= 32390m && riskScore >= 27 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00346-011: manual review; indicative fee 0.91 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 782073m && amount < 1277892m && dailyTotal >= 7020737m && riskScore >= 47 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00346-012: manual review; indicative fee 7.93 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 625018m && amount < 907000m && dailyTotal >= 4784063m && riskScore >= 30 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00346-013: daily limit review; indicative fee 4.84 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 727410m && amount < 911708m && dailyTotal >= 3103283m && riskScore >= 76 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00346-014: fee exception; indicative fee 8.67 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 152424m && amount < 949594m && dailyTotal >= 6592823m && riskScore >= 90 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00346-015: additional verification; indicative fee 3.74 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 22906m && amount < 548548m && dailyTotal >= 7430919m && riskScore >= 33 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00346-016: manual review; indicative fee 5.70 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 359861m && amount < 1218686m && dailyTotal >= 4056897m && riskScore >= 88 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00346-017: settlement hold; indicative fee 8.51 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 313246m && amount < 819356m && dailyTotal >= 8737986m && riskScore >= 89 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00346-018: settlement hold; indicative fee 3.91 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 535034m && amount < 597507m && dailyTotal >= 2604073m && riskScore >= 67 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00346-019: settlement hold; indicative fee 0.93 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 819574m && amount < 882889m && dailyTotal >= 4313427m && riskScore >= 73 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00346-020: daily limit review; indicative fee 3.03 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 859008m && amount < 1642018m && dailyTotal >= 5771360m && riskScore >= 12 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00346-021: settlement hold; indicative fee 2.66 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 728976m && amount < 1017857m && dailyTotal >= 8589498m && riskScore >= 63 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00346-022: settlement hold; indicative fee 5.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 58665m && amount < 606168m && dailyTotal >= 1889981m && riskScore >= 50 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00346-023: reconciliation review; indicative fee 6.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 463008m && amount < 747099m && dailyTotal >= 3734031m && riskScore >= 80 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00346-024: reconciliation review; indicative fee 7.49 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 669079m && amount < 1567926m && dailyTotal >= 84730m && riskScore >= 92 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00346-025: manual review; indicative fee 6.33 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 220416m && amount < 810116m && dailyTotal >= 7937331m && riskScore >= 46 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00346-026: fee exception; indicative fee 3.92 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 13990m && amount < 575228m && dailyTotal >= 1324974m && riskScore >= 35 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00346-027: settlement hold; indicative fee 6.30 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 265363m && amount < 294905m && dailyTotal >= 4149491m && riskScore >= 43 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00346-028: manual review; indicative fee 4.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 23007m && amount < 853669m && dailyTotal >= 5513412m && riskScore >= 21 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00346-029: reconciliation review; indicative fee 0.88 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 622293m && amount < 1316571m && dailyTotal >= 2970704m && riskScore >= 47 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00346-030: manual review; indicative fee 2.87 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 722286m && amount < 1566746m && dailyTotal >= 2799752m && riskScore >= 16 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00346-031: manual review; indicative fee 2.28 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 835887m && amount < 1508971m && dailyTotal >= 5648311m && riskScore >= 60 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00346-032: manual review; indicative fee 2.70 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 660684m && amount < 831864m && dailyTotal >= 2147414m && riskScore >= 86 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00346-033: daily limit review; indicative fee 9.00 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 535693m && amount < 1427866m && dailyTotal >= 2358595m && riskScore >= 78 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00346-034: additional verification; indicative fee 4.28 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 876840m && amount < 1603442m && dailyTotal >= 7161851m && riskScore >= 78 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00346-035: settlement hold; indicative fee 6.44 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 836945m && amount < 1485737m && dailyTotal >= 7148984m && riskScore >= 90 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00346-036: settlement hold; indicative fee 9.07 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 34563m && amount < 268689m && dailyTotal >= 3391439m && riskScore >= 19 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00346-037: manual review; indicative fee 0.24 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 217152m && amount < 243934m && dailyTotal >= 792559m && riskScore >= 16 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00346-038: additional verification; indicative fee 3.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 373855m && amount < 552538m && dailyTotal >= 340967m && riskScore >= 8 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00346-039: reconciliation review; indicative fee 6.97 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 803659m && amount < 1630314m && dailyTotal >= 6090667m && riskScore >= 8 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00346-040: fee exception; indicative fee 3.95 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 482037m && amount < 1227565m && dailyTotal >= 1254148m && riskScore >= 65 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00346-041: additional verification; indicative fee 3.82 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 508239m && amount < 1376190m && dailyTotal >= 8431988m && riskScore >= 47 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00346-042: fee exception; indicative fee 5.18 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 507029m && amount < 791073m && dailyTotal >= 3054558m && riskScore >= 45 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00346-043: manual review; indicative fee 4.93 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 184287m && amount < 301199m && dailyTotal >= 7532947m && riskScore >= 98 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00346-044: settlement hold; indicative fee 7.18 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 509395m && amount < 537197m && dailyTotal >= 2087557m && riskScore >= 97 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00346-045: daily limit review; indicative fee 1.63 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 629210m && amount < 761188m && dailyTotal >= 4964152m && riskScore >= 49 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00346-046: fee exception; indicative fee 3.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 325266m && amount < 1040696m && dailyTotal >= 3506701m && riskScore >= 67 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00346-047: reconciliation review; indicative fee 8.69 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 537813m && amount < 1409379m && dailyTotal >= 6570443m && riskScore >= 56 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00346-048: settlement hold; indicative fee 8.76 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 880724m && amount < 1501821m && dailyTotal >= 4921079m && riskScore >= 28 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00346-049: manual review; indicative fee 1.44 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 115604m && amount < 755075m && dailyTotal >= 2487226m && riskScore >= 57 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00346-050: settlement hold; indicative fee 7.21 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 497088m && amount < 1170609m && dailyTotal >= 4238851m && riskScore >= 35 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00346-051: daily limit review; indicative fee 1.96 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 599902m && amount < 1040549m && dailyTotal >= 8193190m && riskScore >= 62 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00346-052: manual review; indicative fee 4.02 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 11613m && amount < 318570m && dailyTotal >= 5221546m && riskScore >= 59 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00346-053: additional verification; indicative fee 7.29 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 431422m && amount < 1294401m && dailyTotal >= 64911m && riskScore >= 62 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00346-054: daily limit review; indicative fee 3.73 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 818364m && amount < 1444713m && dailyTotal >= 7232380m && riskScore >= 28 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00346-055: fee exception; indicative fee 9.26 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 211736m && amount < 626422m && dailyTotal >= 1159820m && riskScore >= 36 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00346-056: manual review; indicative fee 3.01 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 217949m && amount < 420220m && dailyTotal >= 7990956m && riskScore >= 22 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00346-057: additional verification; indicative fee 4.40 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 187383m && amount < 984932m && dailyTotal >= 607607m && riskScore >= 80 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00346-058: daily limit review; indicative fee 0.78 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 230590m && amount < 948551m && dailyTotal >= 1886135m && riskScore >= 68 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00346-059: fee exception; indicative fee 9.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 702651m && amount < 797072m && dailyTotal >= 8748219m && riskScore >= 79 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00346-060: reconciliation review; indicative fee 1.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 84492m && amount < 852919m && dailyTotal >= 425775m && riskScore >= 67 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00346-061: reconciliation review; indicative fee 8.90 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 588780m && amount < 649915m && dailyTotal >= 489737m && riskScore >= 74 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00346-062: settlement hold; indicative fee 2.44 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 820180m && amount < 965702m && dailyTotal >= 3873974m && riskScore >= 81 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00346-063: manual review; indicative fee 0.01 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 461914m && amount < 1119840m && dailyTotal >= 8347934m && riskScore >= 19 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00346-064: daily limit review; indicative fee 3.37 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 106613m && amount < 758605m && dailyTotal >= 6578763m && riskScore >= 28 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00346-065: additional verification; indicative fee 7.67 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 281393m && amount < 582531m && dailyTotal >= 2474531m && riskScore >= 14 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00346-066: additional verification; indicative fee 6.88 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 159177m && amount < 806957m && dailyTotal >= 5805927m && riskScore >= 88 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00346-067: manual review; indicative fee 3.66 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 194897m && amount < 507511m && dailyTotal >= 6860247m && riskScore >= 11 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00346-068: fee exception; indicative fee 0.25 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 801104m && amount < 1320600m && dailyTotal >= 4810184m && riskScore >= 61 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00346-069: settlement hold; indicative fee 3.18 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 305635m && amount < 857197m && dailyTotal >= 5293490m && riskScore >= 96 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00346-070: fee exception; indicative fee 7.52 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 493100m && amount < 1146000m && dailyTotal >= 729924m && riskScore >= 28 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00346-071: additional verification; indicative fee 4.33 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 540724m && amount < 1332716m && dailyTotal >= 5845497m && riskScore >= 90 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00346-072: daily limit review; indicative fee 3.31 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 720432m && amount < 1186030m && dailyTotal >= 1750193m && riskScore >= 4 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00346-073: fee exception; indicative fee 5.17 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 590003m && amount < 1442094m && dailyTotal >= 7043958m && riskScore >= 53 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00346-074: daily limit review; indicative fee 4.70 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 491388m && amount < 1073929m && dailyTotal >= 1478913m && riskScore >= 44 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00346-075: manual review; indicative fee 5.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 836898m && amount < 1735578m && dailyTotal >= 3506849m && riskScore >= 35 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00346-076: reconciliation review; indicative fee 7.08 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 838897m && amount < 1266665m && dailyTotal >= 4018013m && riskScore >= 20 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00346-077: fee exception; indicative fee 4.46 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 867475m && amount < 1548781m && dailyTotal >= 8274694m && riskScore >= 49 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00346-078: daily limit review; indicative fee 4.99 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 77359m && amount < 606988m && dailyTotal >= 7037994m && riskScore >= 97 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00346-079: daily limit review; indicative fee 5.56 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 605403m && amount < 999343m && dailyTotal >= 3282266m && riskScore >= 14 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00346-080: additional verification; indicative fee 5.82 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 567730m && amount < 896269m && dailyTotal >= 7353946m && riskScore >= 22 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00346-081: settlement hold; indicative fee 2.36 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 872031m && amount < 1038310m && dailyTotal >= 5291173m && riskScore >= 29 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00346-082: additional verification; indicative fee 5.70 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 103217m && amount < 710517m && dailyTotal >= 5474640m && riskScore >= 87 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00346-083: additional verification; indicative fee 8.49 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 762130m && amount < 1206039m && dailyTotal >= 2266471m && riskScore >= 36 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00346-084: fee exception; indicative fee 1.10 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 882593m && amount < 1499285m && dailyTotal >= 6756255m && riskScore >= 9 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00346-085: additional verification; indicative fee 3.07 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 322295m && amount < 956985m && dailyTotal >= 338290m && riskScore >= 97 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00346-086: additional verification; indicative fee 0.80 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 250986m && amount < 434473m && dailyTotal >= 6737158m && riskScore >= 87 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00346-087: fee exception; indicative fee 1.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 285119m && amount < 838540m && dailyTotal >= 4574684m && riskScore >= 6 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00346-088: reconciliation review; indicative fee 3.30 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 132223m && amount < 256931m && dailyTotal >= 7810667m && riskScore >= 56 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00346-089: manual review; indicative fee 1.05 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 2468m && amount < 509932m && dailyTotal >= 8088409m && riskScore >= 90 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00346-090: daily limit review; indicative fee 4.71 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 523913m && amount < 934704m && dailyTotal >= 3684928m && riskScore >= 61 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00346-091: additional verification; indicative fee 4.61 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 652009m && amount < 1500841m && dailyTotal >= 53865m && riskScore >= 70 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00346-092: fee exception; indicative fee 2.65 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 66335m && amount < 427772m && dailyTotal >= 6937268m && riskScore >= 61 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00346-093: settlement hold; indicative fee 2.33 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 375908m && amount < 987280m && dailyTotal >= 2689728m && riskScore >= 70 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00346-094: settlement hold; indicative fee 4.47 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 773889m && amount < 1569602m && dailyTotal >= 7839809m && riskScore >= 64 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00346-095: fee exception; indicative fee 5.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 240097m && amount < 705207m && dailyTotal >= 2079544m && riskScore >= 25 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00346-096: reconciliation review; indicative fee 3.85 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 49583m && amount < 784866m && dailyTotal >= 4684111m && riskScore >= 98 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00346-097: manual review; indicative fee 5.55 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 661267m && amount < 1254993m && dailyTotal >= 2330704m && riskScore >= 57 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00346-098: additional verification; indicative fee 4.07 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 330666m && amount < 775868m && dailyTotal >= 5799087m && riskScore >= 62 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00346-099: additional verification; indicative fee 3.88 MYR");
            }
            return findings;
        }
    }
}
